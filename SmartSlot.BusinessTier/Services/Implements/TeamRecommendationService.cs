using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartSlot.BusinessTier.Configuration;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Recommendations;
using SmartSlot.BusinessTier.Scoring;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.DataTier.Abstractions;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;
using System.Text.Json;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class TeamRecommendationService : ITeamRecommendationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly ScoringOptions _scoringOptions;
        private readonly MatchingScoreCalculator _calculator;
        private readonly TeamOptimizationEngine _optimizer;

        public TeamRecommendationService(
            IUnitOfWork unitOfWork,
            IClock clock,
            IOptions<ScoringOptions> scoringOptions)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
            _scoringOptions = scoringOptions.Value;
            _calculator = new MatchingScoreCalculator(_scoringOptions);
            _optimizer = new TeamOptimizationEngine(_scoringOptions, _calculator);
        }

        public async Task<RecommendationRunResponse> GenerateAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            var context = await LoadContextAsync(projectId, cancellationToken);
            EnsureProjectCanRecommend(context.Project);

            if (context.Requirements.Count == 0)
            {
                throw new AppException("Project must have at least one requirement before generating recommendations.");
            }

            var candidates = _optimizer.FilterCandidates(
                context.Project,
                context.Requirements,
                context.Employees,
                context.Availabilities,
                context.ConfirmedAssignments);

            var teams = _optimizer.FindTopTeams(context.Project, context.Requirements, candidates);
            if (teams.Count == 0)
            {
                throw new AppException("No feasible team could be generated for this project.");
            }

            var run = new RecommendationRun
            {
                ProjectId = projectId,
                AlgorithmVersion = _scoringOptions.AlgorithmVersion,
                CreatedAt = _clock.UtcNow,
                Status = RecommendationRunStatus.Completed,
                InputSnapshot = JsonSerializer.Serialize(new
                {
                    projectId,
                    projectName = context.Project.Name,
                    startDate = context.Project.StartDate,
                    endDate = context.Project.EndDate,
                    algorithmVersion = _scoringOptions.AlgorithmVersion,
                    weights = _scoringOptions,
                    requirements = context.Requirements.Select(r => new
                    {
                        r.Id,
                        r.RoleName,
                        r.RequiredHeadcount,
                        r.RequiredHoursPerWeek,
                        r.MinExperienceYears
                    })
                })
            };

            var rank = 1;
            foreach (var team in teams)
            {
                run.TeamRecommendations.Add(MapTeamEntity(run, team, rank++, parentId: null));
            }

            if (context.Project.Status == ProjectStatus.Draft)
            {
                var project = await _unitOfWork.GetRepository<Project>().FirstOrDefaultAsync(
                    predicate: p => p.Id == projectId,
                    asNoTracking: false,
                    cancellationToken: cancellationToken);
                if (project != null)
                {
                    project.Status = ProjectStatus.Planning;
                }
            }

            await _unitOfWork.GetRepository<RecommendationRun>().InsertAsync(run, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return await GetRunResponseAsync(run.Id, cancellationToken);
        }

        public async Task<IList<RecommendationRunResponse>> GetByProjectAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            var projectExists = await _unitOfWork.GetRepository<Project>().AnyAsync(p => p.Id == projectId, cancellationToken);
            if (!projectExists)
            {
                throw new NotFoundAppException("Project not found.");
            }

            var runs = await QueryRuns()
                .Where(r => r.ProjectId == projectId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);

            return runs.Select(MapRun).ToList();
        }

        public async Task<TeamRecommendationResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var recommendation = await QueryRecommendations()
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (recommendation == null)
            {
                throw new NotFoundAppException("Recommendation not found.");
            }

            return MapRecommendation(recommendation);
        }

        public async Task<SimulatedTeamResponse> SimulateAsync(
            int id,
            SimulateRecommendationRequest request,
            CancellationToken cancellationToken = default)
        {
            var recommendation = await QueryRecommendations()
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (recommendation == null)
            {
                throw new NotFoundAppException("Recommendation not found.");
            }

            var evaluation = await EvaluateMembersAsync(
                recommendation.RecommendationRun.ProjectId,
                request.Members,
                requireCompleteTeam: false,
                cancellationToken);

            return new SimulatedTeamResponse
            {
                ProjectId = recommendation.RecommendationRun.ProjectId,
                SourceRecommendationId = recommendation.Id,
                IsPartialTeam = evaluation.IsPartialTeam,
                IsFeasible = evaluation.IsFeasible,
                InfeasibleReason = evaluation.InfeasibleReason,
                TotalScore = evaluation.TotalScore,
                AverageIndividualScore = evaluation.AverageIndividualScore,
                WorkloadBalanceScore = evaluation.WorkloadBalanceScore,
                Explanation = evaluation.Explanation,
                Members = evaluation.Members.Select(MapMemberScore).ToList()
            };
        }

        internal async Task<TeamEvaluation> EvaluateMembersAsync(
            int projectId,
            IEnumerable<RecommendationMemberRequest> members,
            bool requireCompleteTeam,
            CancellationToken cancellationToken)
        {
            var context = await LoadContextAsync(projectId, cancellationToken);
            var scores = new List<CandidateScore>();

            foreach (var member in members)
            {
                var employee = context.Employees.FirstOrDefault(e => e.Id == member.EmployeeId)
                    ?? await LoadEmployeeAsync(member.EmployeeId, cancellationToken);
                var requirement = context.Requirements.FirstOrDefault(r => r.Id == member.ProjectRequirementId);

                if (employee == null)
                {
                    throw new NotFoundAppException($"Employee {member.EmployeeId} not found.");
                }

                if (requirement == null)
                {
                    throw new AppException($"Requirement {member.ProjectRequirementId} does not belong to this project.");
                }

                scores.Add(_calculator.EvaluateCandidate(
                    employee,
                    context.Project,
                    requirement,
                    context.Availabilities,
                    context.ConfirmedAssignments));
            }

            return _calculator.EvaluateTeam(context.Project, context.Requirements, scores, requireCompleteTeam);
        }

        internal async Task<RecommendationContext> LoadContextAsync(int projectId, CancellationToken cancellationToken)
        {
            var project = await _unitOfWork.GetRepository<Project>()
                .GetQueryable()
                .AsNoTracking()
                .Include(p => p.ProjectRequirements)
                .ThenInclude(r => r.RequirementSkills)
                .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

            if (project == null)
            {
                throw new NotFoundAppException("Project not found.");
            }

            var employees = await _unitOfWork.GetRepository<Employee>()
                .GetQueryable()
                .AsNoTracking()
                .Include(e => e.EmployeeSkills)
                .Where(e => e.Status == RecordStatus.Active)
                .ToListAsync(cancellationToken);

            var employeeIds = employees.Select(e => e.Id).ToList();

            var availabilities = await _unitOfWork.GetRepository<EmployeeAvailability>()
                .GetQueryable()
                .AsNoTracking()
                .Where(a => employeeIds.Contains(a.EmployeeId))
                .ToListAsync(cancellationToken);

            var confirmedAssignments = await _unitOfWork.GetRepository<ProjectAssignment>()
                .GetQueryable()
                .AsNoTracking()
                .Where(a => employeeIds.Contains(a.EmployeeId) && a.Status == AssignmentStatus.Confirmed)
                .ToListAsync(cancellationToken);

            return new RecommendationContext
            {
                Project = project,
                Requirements = project.ProjectRequirements.OrderBy(r => r.Id).ToList(),
                Employees = employees,
                Availabilities = availabilities,
                ConfirmedAssignments = confirmedAssignments
            };
        }

        private async Task<Employee?> LoadEmployeeAsync(int employeeId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.GetRepository<Employee>()
                .GetQueryable()
                .AsNoTracking()
                .Include(e => e.EmployeeSkills)
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
        }

        private IQueryable<RecommendationRun> QueryRuns()
        {
            return _unitOfWork.GetRepository<RecommendationRun>()
                .GetQueryable()
                .AsNoTracking()
                .Include(r => r.TeamRecommendations)
                .ThenInclude(t => t.RecommendationMembers)
                .ThenInclude(m => m.Employee)
                .Include(r => r.TeamRecommendations)
                .ThenInclude(t => t.RecommendationMembers)
                .ThenInclude(m => m.ProjectRequirement);
        }

        private IQueryable<TeamRecommendation> QueryRecommendations()
        {
            return _unitOfWork.GetRepository<TeamRecommendation>()
                .GetQueryable()
                .AsNoTracking()
                .Include(t => t.RecommendationRun)
                .Include(t => t.RecommendationMembers)
                .ThenInclude(m => m.Employee)
                .Include(t => t.RecommendationMembers)
                .ThenInclude(m => m.ProjectRequirement);
        }

        private async Task<RecommendationRunResponse> GetRunResponseAsync(int runId, CancellationToken cancellationToken)
        {
            var run = await QueryRuns().FirstAsync(r => r.Id == runId, cancellationToken);
            return MapRun(run);
        }

        private static void EnsureProjectCanRecommend(Project project)
        {
            if (project.Status is ProjectStatus.Completed or ProjectStatus.Cancelled)
            {
                throw new AppException("Cannot generate recommendations for a completed or cancelled project.");
            }
        }

        private static TeamRecommendation MapTeamEntity(
            RecommendationRun run,
            TeamEvaluation team,
            int rank,
            int? parentId)
        {
            var entity = new TeamRecommendation
            {
                RecommendationRun = run,
                ParentRecommendationId = parentId,
                Rank = rank,
                IsPartialTeam = team.IsPartialTeam,
                TotalScore = team.TotalScore,
                AverageIndividualScore = team.AverageIndividualScore,
                WorkloadBalanceScore = team.WorkloadBalanceScore,
                Explanation = team.Explanation,
                Status = RecommendationStatus.Suggested
            };

            foreach (var member in team.Members)
            {
                entity.RecommendationMembers.Add(new RecommendationMember
                {
                    EmployeeId = member.EmployeeId,
                    ProjectRequirementId = member.ProjectRequirementId,
                    AllocatedHoursPerWeek = member.AllocatedHoursPerWeek,
                    PeakUtilization = member.PeakUtilization,
                    IndividualScore = member.IndividualScore,
                    SkillScore = member.SkillScore,
                    AvailabilityScore = member.AvailabilityScore,
                    ExperienceScore = member.ExperienceScore,
                    DeadlineScore = member.DeadlineScore
                });
            }

            return entity;
        }

        private static RecommendationRunResponse MapRun(RecommendationRun run)
        {
            return new RecommendationRunResponse
            {
                Id = run.Id,
                ProjectId = run.ProjectId,
                AlgorithmVersion = run.AlgorithmVersion,
                CreatedAt = run.CreatedAt,
                Status = run.Status,
                Recommendations = run.TeamRecommendations
                    .OrderBy(t => t.ParentRecommendationId.HasValue)
                    .ThenBy(t => t.IsPartialTeam)
                    .ThenBy(t => t.Rank)
                    .Select(MapRecommendation)
                    .ToList()
            };
        }

        internal static TeamRecommendationResponse MapRecommendation(TeamRecommendation recommendation)
        {
            return new TeamRecommendationResponse
            {
                Id = recommendation.Id,
                RecommendationRunId = recommendation.RecommendationRunId,
                ProjectId = recommendation.RecommendationRun?.ProjectId ?? 0,
                ParentRecommendationId = recommendation.ParentRecommendationId,
                Rank = recommendation.Rank,
                IsPartialTeam = recommendation.IsPartialTeam,
                TotalScore = recommendation.TotalScore,
                AverageIndividualScore = recommendation.AverageIndividualScore,
                WorkloadBalanceScore = recommendation.WorkloadBalanceScore,
                Explanation = recommendation.Explanation,
                Status = recommendation.Status,
                CreatedAt = recommendation.CreatedAt,
                Members = recommendation.RecommendationMembers
                    .OrderBy(m => m.ProjectRequirement.RoleName)
                    .ThenBy(m => m.Employee.FullName)
                    .Select(m => new RecommendationMemberResponse
                    {
                        EmployeeId = m.EmployeeId,
                        EmployeeName = m.Employee?.FullName ?? string.Empty,
                        ProjectRequirementId = m.ProjectRequirementId,
                        RoleName = m.ProjectRequirement?.RoleName ?? string.Empty,
                        AllocatedHoursPerWeek = m.AllocatedHoursPerWeek,
                        PeakUtilization = m.PeakUtilization,
                        IndividualScore = m.IndividualScore,
                        SkillScore = m.SkillScore,
                        AvailabilityScore = m.AvailabilityScore,
                        ExperienceScore = m.ExperienceScore,
                        DeadlineScore = m.DeadlineScore
                    })
                    .ToList()
            };
        }

        private static RecommendationMemberResponse MapMemberScore(CandidateScore member)
        {
            return new RecommendationMemberResponse
            {
                EmployeeId = member.EmployeeId,
                EmployeeName = member.EmployeeName,
                ProjectRequirementId = member.ProjectRequirementId,
                RoleName = member.RoleName,
                AllocatedHoursPerWeek = member.AllocatedHoursPerWeek,
                PeakUtilization = member.PeakUtilization,
                IndividualScore = member.IndividualScore,
                SkillScore = member.SkillScore,
                AvailabilityScore = member.AvailabilityScore,
                ExperienceScore = member.ExperienceScore,
                DeadlineScore = member.DeadlineScore
            };
        }

        internal sealed class RecommendationContext
        {
            public Project Project { get; set; } = null!;
            public List<ProjectRequirement> Requirements { get; set; } = new();
            public List<Employee> Employees { get; set; } = new();
            public List<EmployeeAvailability> Availabilities { get; set; } = new();
            public List<ProjectAssignment> ConfirmedAssignments { get; set; } = new();
        }
    }
}
