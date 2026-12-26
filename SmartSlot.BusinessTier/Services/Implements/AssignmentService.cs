using Microsoft.EntityFrameworkCore;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Assignments;
using SmartSlot.BusinessTier.Payload.Recommendations;
using SmartSlot.BusinessTier.Scoring;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.DataTier.Abstractions;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;
using System.Data;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly TeamRecommendationService _recommendationService;

        public AssignmentService(
            IUnitOfWork unitOfWork,
            IClock clock,
            TeamRecommendationService recommendationService)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
            _recommendationService = recommendationService;
        }

        public async Task<TeamRecommendationResponse> ApproveAsync(
            int recommendationId,
            int managerId,
            RecommendationDecisionRequest request,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            var recommendation = await GetTrackedRecommendationAsync(recommendationId, cancellationToken);
            EnsureSuggested(recommendation);

            if (recommendation.IsPartialTeam)
            {
                throw new AppException("Cannot approve a partial team.");
            }

            var memberRequests = recommendation.RecommendationMembers
                .Select(m => new RecommendationMemberRequest
                {
                    EmployeeId = m.EmployeeId,
                    ProjectRequirementId = m.ProjectRequirementId
                })
                .ToList();

            var evaluation = await _recommendationService.EvaluateMembersAsync(
                recommendation.RecommendationRun.ProjectId,
                memberRequests,
                requireCompleteTeam: true,
                cancellationToken);

            if (!evaluation.IsFeasible)
            {
                throw new ConflictAppException(evaluation.InfeasibleReason ?? "Team is no longer feasible.");
            }

            var projectId = recommendation.RecommendationRun.ProjectId;
            var hasConfirmed = await _unitOfWork.GetRepository<ProjectAssignment>().AnyAsync(
                a => a.ProjectId == projectId && a.Status == AssignmentStatus.Confirmed,
                cancellationToken);

            if (hasConfirmed)
            {
                throw new ConflictAppException("This project already has confirmed assignments.");
            }

            var project = await _unitOfWork.GetRepository<Project>().FirstOrDefaultAsync(
                predicate: p => p.Id == projectId,
                asNoTracking: false,
                cancellationToken: cancellationToken)
                ?? throw new NotFoundAppException("Project not found.");

            foreach (var member in evaluation.Members)
            {
                await _unitOfWork.GetRepository<ProjectAssignment>().InsertAsync(
                    new ProjectAssignment
                    {
                        ProjectId = projectId,
                        EmployeeId = member.EmployeeId,
                        ProjectRequirementId = member.ProjectRequirementId,
                        TeamRecommendationId = recommendation.Id,
                        AllocatedHoursPerWeek = member.AllocatedHoursPerWeek,
                        StartDate = project.StartDate,
                        EndDate = project.EndDate,
                        Status = AssignmentStatus.Confirmed
                    },
                    cancellationToken);
            }

            recommendation.Status = RecommendationStatus.Approved;
            recommendation.TotalScore = evaluation.TotalScore;
            recommendation.AverageIndividualScore = evaluation.AverageIndividualScore;
            recommendation.WorkloadBalanceScore = evaluation.WorkloadBalanceScore;
            recommendation.Explanation = evaluation.Explanation;
            project.Status = ProjectStatus.Active;

            await AddDecisionAsync(recommendation.Id, managerId, DecisionType.Approved, request.Note, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await _recommendationService.GetByIdAsync(recommendation.Id, cancellationToken);
        }

        public async Task<TeamRecommendationResponse> RejectAsync(
            int recommendationId,
            int managerId,
            RecommendationDecisionRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Note))
            {
                throw new AppException("Reject note is required.");
            }

            var recommendation = await GetTrackedRecommendationAsync(recommendationId, cancellationToken);
            EnsureSuggested(recommendation);

            recommendation.Status = RecommendationStatus.Rejected;
            await AddDecisionAsync(recommendation.Id, managerId, DecisionType.Rejected, request.Note, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return await _recommendationService.GetByIdAsync(recommendation.Id, cancellationToken);
        }

        public async Task<TeamRecommendationResponse> AdjustAsync(
            int recommendationId,
            int managerId,
            AdjustRecommendationRequest request,
            CancellationToken cancellationToken = default)
        {
            var original = await GetTrackedRecommendationAsync(recommendationId, cancellationToken);
            EnsureSuggested(original);

            var evaluation = await _recommendationService.EvaluateMembersAsync(
                original.RecommendationRun.ProjectId,
                request.Members,
                requireCompleteTeam: false,
                cancellationToken);

            if (!evaluation.IsFeasible)
            {
                throw new ConflictAppException(evaluation.InfeasibleReason ?? "Adjusted team is not feasible.");
            }

            original.Status = RecommendationStatus.Modified;

            var adjusted = new TeamRecommendation
            {
                RecommendationRunId = original.RecommendationRunId,
                ParentRecommendationId = original.Id,
                Rank = original.Rank,
                IsPartialTeam = evaluation.IsPartialTeam,
                TotalScore = evaluation.TotalScore,
                AverageIndividualScore = evaluation.AverageIndividualScore,
                WorkloadBalanceScore = evaluation.WorkloadBalanceScore,
                Explanation = evaluation.Explanation,
                Status = RecommendationStatus.Suggested
            };

            foreach (var member in evaluation.Members)
            {
                adjusted.RecommendationMembers.Add(new RecommendationMember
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

            await _unitOfWork.GetRepository<TeamRecommendation>().InsertAsync(adjusted, cancellationToken);
            await AddDecisionAsync(original.Id, managerId, DecisionType.Modified, request.Note, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return await _recommendationService.GetByIdAsync(adjusted.Id, cancellationToken);
        }

        public async Task<IList<ProjectAssignmentResponse>> GetByProjectAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            var projectExists = await _unitOfWork.GetRepository<Project>().AnyAsync(p => p.Id == projectId, cancellationToken);
            if (!projectExists)
            {
                throw new NotFoundAppException("Project not found.");
            }

            var assignments = await _unitOfWork.GetRepository<ProjectAssignment>()
                .GetQueryable()
                .AsNoTracking()
                .Include(a => a.Employee)
                .Include(a => a.ProjectRequirement)
                .Where(a => a.ProjectId == projectId)
                .OrderBy(a => a.ProjectRequirement.RoleName)
                .ThenBy(a => a.Employee.FullName)
                .ToListAsync(cancellationToken);

            return assignments.Select(a => new ProjectAssignmentResponse
            {
                Id = a.Id,
                ProjectId = a.ProjectId,
                EmployeeId = a.EmployeeId,
                EmployeeName = a.Employee.FullName,
                ProjectRequirementId = a.ProjectRequirementId,
                RoleName = a.ProjectRequirement.RoleName,
                TeamRecommendationId = a.TeamRecommendationId,
                AllocatedHoursPerWeek = a.AllocatedHoursPerWeek,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                Status = a.Status
            }).ToList();
        }

        public async Task<SimulatedTeamResponse> SimulateManualAsync(
            int projectId,
            ManualAssignmentRequest request,
            CancellationToken cancellationToken = default)
        {
            await EnsureProjectCanAssignAsync(projectId, cancellationToken);

            var evaluation = await _recommendationService.EvaluateMembersAsync(
                projectId,
                request.Members,
                requireCompleteTeam: true,
                cancellationToken);

            return new SimulatedTeamResponse
            {
                ProjectId = projectId,
                SourceRecommendationId = null,
                IsPartialTeam = evaluation.IsPartialTeam,
                IsFeasible = evaluation.IsFeasible,
                InfeasibleReason = evaluation.InfeasibleReason,
                TotalScore = evaluation.TotalScore,
                AverageIndividualScore = evaluation.AverageIndividualScore,
                WorkloadBalanceScore = evaluation.WorkloadBalanceScore,
                Explanation = evaluation.Explanation,
                Members = evaluation.Members.Select(MapManualMember).ToList()
            };
        }

        public async Task<IList<ProjectAssignmentResponse>> AssignManualAsync(
            int projectId,
            int managerId,
            ManualAssignmentRequest request,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            var project = await EnsureProjectCanAssignAsync(projectId, cancellationToken, tracked: true);

            var evaluation = await _recommendationService.EvaluateMembersAsync(
                projectId,
                request.Members,
                requireCompleteTeam: true,
                cancellationToken);

            if (!evaluation.IsFeasible)
            {
                throw new ConflictAppException(evaluation.InfeasibleReason ?? "Manual team is not feasible.");
            }

            foreach (var member in evaluation.Members)
            {
                await _unitOfWork.GetRepository<ProjectAssignment>().InsertAsync(
                    new ProjectAssignment
                    {
                        ProjectId = projectId,
                        EmployeeId = member.EmployeeId,
                        ProjectRequirementId = member.ProjectRequirementId,
                        TeamRecommendationId = null,
                        AllocatedHoursPerWeek = member.AllocatedHoursPerWeek,
                        StartDate = project.StartDate,
                        EndDate = project.EndDate,
                        Status = AssignmentStatus.Confirmed,
                        CreatedAt = _clock.UtcNow
                    },
                    cancellationToken);
            }

            project.Status = ProjectStatus.Active;
            project.UpdatedAt = _clock.UtcNow;

            await _unitOfWork.CommitAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetByProjectAsync(projectId, cancellationToken);
        }

        private async Task<Project> EnsureProjectCanAssignAsync(
            int projectId,
            CancellationToken cancellationToken,
            bool tracked = false)
        {
            var project = await _unitOfWork.GetRepository<Project>().FirstOrDefaultAsync(
                predicate: p => p.Id == projectId,
                asNoTracking: !tracked,
                cancellationToken: cancellationToken)
                ?? throw new NotFoundAppException("Project not found.");

            if (project.Status is ProjectStatus.Completed or ProjectStatus.Cancelled)
            {
                throw new AppException("Cannot assign a completed or cancelled project.");
            }

            var hasRequirements = await _unitOfWork.GetRepository<ProjectRequirement>().AnyAsync(
                r => r.ProjectId == projectId,
                cancellationToken);
            if (!hasRequirements)
            {
                throw new AppException("Project must have at least one requirement before manual assignment.");
            }

            var hasConfirmed = await _unitOfWork.GetRepository<ProjectAssignment>().AnyAsync(
                a => a.ProjectId == projectId && a.Status == AssignmentStatus.Confirmed,
                cancellationToken);
            if (hasConfirmed)
            {
                throw new ConflictAppException("This project already has confirmed assignments.");
            }

            return project;
        }

        private static RecommendationMemberResponse MapManualMember(CandidateScore member)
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

        private async Task<TeamRecommendation> GetTrackedRecommendationAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var recommendation = await _unitOfWork.GetRepository<TeamRecommendation>()
                .GetQueryable()
                .Include(t => t.RecommendationRun)
                .Include(t => t.RecommendationMembers)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (recommendation == null)
            {
                throw new NotFoundAppException("Recommendation not found.");
            }

            return recommendation;
        }

        private async Task AddDecisionAsync(
            int recommendationId,
            int managerId,
            DecisionType decision,
            string? note,
            CancellationToken cancellationToken)
        {
            await _unitOfWork.GetRepository<AssignmentDecision>().InsertAsync(
                new AssignmentDecision
                {
                    TeamRecommendationId = recommendationId,
                    ManagerId = managerId,
                    Decision = decision,
                    Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                    CreatedAt = _clock.UtcNow
                },
                cancellationToken);
        }

        private static void EnsureSuggested(TeamRecommendation recommendation)
        {
            if (recommendation.Status != RecommendationStatus.Suggested)
            {
                throw new ConflictAppException("Only suggested recommendations can be decided.");
            }
        }
    }
}
