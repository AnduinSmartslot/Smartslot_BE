using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.AI;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;
using System.Text.Json;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class AIAssignmentExplanationService : IAIAssignmentExplanationService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILlmClient _llmClient;
        private readonly ILogger<AIAssignmentExplanationService> _logger;

        public AIAssignmentExplanationService(
            IUnitOfWork unitOfWork,
            ILlmClient llmClient,
            ILogger<AIAssignmentExplanationService> logger)
        {
            _unitOfWork = unitOfWork;
            _llmClient = llmClient;
            _logger = logger;
        }

        public async Task<AiExplanationResponse> GenerateAsync(
            int projectId,
            GenerateAiExplanationRequest request,
            CancellationToken cancellationToken = default)
        {
            var project = await _unitOfWork.GetRepository<Project>()
                .GetQueryable()
                .AsNoTracking()
                .Include(p => p.ProjectRequirements)
                .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
                ?? throw new NotFoundAppException("Project not found.");

            var recommendation = await _unitOfWork.GetRepository<TeamRecommendation>()
                .GetQueryable()
                .Include(t => t.RecommendationRun)
                .Include(t => t.RecommendationMembers)
                .ThenInclude(m => m.Employee)
                .Include(t => t.RecommendationMembers)
                .ThenInclude(m => m.ProjectRequirement)
                .FirstOrDefaultAsync(t => t.Id == request.RecommendationId, cancellationToken)
                ?? throw new NotFoundAppException("Recommendation not found.");

            if (recommendation.RecommendationRun.ProjectId != projectId)
            {
                throw new AppException("Recommendation does not belong to this project.");
            }

            var facts = await BuildFactsAsync(project, recommendation, cancellationToken);
            var fallback = BuildFallback(facts);
            var response = fallback;

            if (!_llmClient.IsConfigured)
            {
                response.UsedFallback = true;
                response.Source = "fallback";
                response.FallbackReason = "LLM API key is not configured.";
            }
            else
            {
                try
                {
                    var llmJson = await _llmClient.CompleteJsonAsync(
                        BuildSystemPrompt(),
                        BuildUserPrompt(facts),
                        cancellationToken);
                    response = MergeLlmExplanation(facts, fallback, llmJson);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "LLM explanation failed for recommendation {RecommendationId}.", recommendation.Id);
                    response = fallback;
                    response.UsedFallback = true;
                    response.Source = "fallback";
                    response.FallbackReason = "LLM request failed. Algorithmic explanation was used.";
                }
            }

            response.ProjectId = projectId;
            response.RecommendationId = recommendation.Id;
            recommendation.Explanation = response.Explanation;
            await _unitOfWork.CommitAsync(cancellationToken);

            return response;
        }

        private async Task<AiExplanationFactsResponse> BuildFactsAsync(
            Project project,
            TeamRecommendation recommendation,
            CancellationToken cancellationToken)
        {
            var memberEmployeeIds = recommendation.RecommendationMembers
                .Select(m => m.EmployeeId)
                .Distinct()
                .ToList();

            var employees = await _unitOfWork.GetRepository<Employee>()
                .GetQueryable()
                .AsNoTracking()
                .Where(e => memberEmployeeIds.Contains(e.Id))
                .ToListAsync(cancellationToken);

            var availabilities = await _unitOfWork.GetRepository<EmployeeAvailability>()
                .GetQueryable()
                .AsNoTracking()
                .Where(a => memberEmployeeIds.Contains(a.EmployeeId))
                .ToListAsync(cancellationToken);

            var confirmedAssignments = await _unitOfWork.GetRepository<ProjectAssignment>()
                .GetQueryable()
                .AsNoTracking()
                .Where(a => memberEmployeeIds.Contains(a.EmployeeId) && a.Status == AssignmentStatus.Confirmed)
                .ToListAsync(cancellationToken);

            var siblings = await _unitOfWork.GetRepository<TeamRecommendation>()
                .GetQueryable()
                .AsNoTracking()
                .Include(t => t.RecommendationMembers)
                .ThenInclude(m => m.Employee)
                .Where(t =>
                    t.RecommendationRunId == recommendation.RecommendationRunId &&
                    t.ParentRecommendationId == null)
                .OrderBy(t => t.IsPartialTeam)
                .ThenBy(t => t.Rank)
                .ToListAsync(cancellationToken);

            var facts = new AiExplanationFactsResponse
            {
                ProjectName = project.Name,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Rank = recommendation.Rank,
                IsPartialTeam = recommendation.IsPartialTeam,
                Status = recommendation.Status.ToString(),
                TotalScore = recommendation.TotalScore,
                AverageIndividualScore = recommendation.AverageIndividualScore,
                WorkloadBalanceScore = recommendation.WorkloadBalanceScore,
                AlgorithmVersion = recommendation.RecommendationRun.AlgorithmVersion,
                AlgorithmicExplanation = recommendation.Explanation ?? string.Empty,
                Requirements = project.ProjectRequirements
                    .OrderBy(r => r.RoleName)
                    .Select(r => new AiRequirementFactResponse
                    {
                        RequirementId = r.Id,
                        RoleName = r.RoleName,
                        RequiredHeadcount = r.RequiredHeadcount,
                        RequiredHoursPerWeek = r.RequiredHoursPerWeek,
                        MinExperienceYears = r.MinExperienceYears
                    })
                    .ToList(),
                SiblingTeams = siblings.Select(t => new AiSiblingTeamFactResponse
                {
                    RecommendationId = t.Id,
                    Rank = t.Rank,
                    IsPartialTeam = t.IsPartialTeam,
                    TotalScore = t.TotalScore,
                    AverageIndividualScore = t.AverageIndividualScore,
                    WorkloadBalanceScore = t.WorkloadBalanceScore,
                    MemberNames = t.RecommendationMembers
                        .Select(m => m.Employee?.FullName ?? $"Employee {m.EmployeeId}")
                        .OrderBy(name => name)
                        .ToList()
                }).ToList()
            };

            foreach (var member in recommendation.RecommendationMembers
                .OrderBy(m => m.ProjectRequirement?.RoleName)
                .ThenBy(m => m.Employee?.FullName))
            {
                var employee = employees.FirstOrDefault(e => e.Id == member.EmployeeId) ?? member.Employee
                    ?? throw new NotFoundAppException($"Employee {member.EmployeeId} not found.");
                var currentProjectHours = confirmedAssignments
                    .Where(a => a.ProjectId == project.Id && a.EmployeeId == member.EmployeeId)
                    .Sum(a => a.AllocatedHoursPerWeek);

                var weeks = WorkloadCalculator.CalculateWeeks(
                    employee,
                    availabilities.Where(a => a.EmployeeId == employee.Id),
                    confirmedAssignments.Where(a => a.EmployeeId == employee.Id),
                    project.StartDate,
                    project.EndDate);

                var weekFacts = weeks.Select(week =>
                {
                    var committedWithoutThisProject = Math.Max(0, week.CommittedHours - currentProjectHours);
                    var availableBefore = week.AvailableHours + currentProjectHours;
                    var availableAfter = availableBefore - member.AllocatedHoursPerWeek;
                    var utilizationAfter = week.EffectiveCapacityHours <= 0
                        ? 100
                        : Math.Round((committedWithoutThisProject + member.AllocatedHoursPerWeek) / week.EffectiveCapacityHours * 100, 2);

                    return new AiMemberWeekFactResponse
                    {
                        WeekStart = week.WeekStart,
                        WeekEnd = week.WeekEnd,
                        EffectiveCapacityHours = week.EffectiveCapacityHours,
                        CommittedHours = committedWithoutThisProject,
                        AvailableHoursBeforeAssignment = availableBefore,
                        AvailableHoursAfterAssignment = availableAfter,
                        UtilizationAfterAssignment = utilizationAfter
                    };
                }).ToList();

                facts.Members.Add(new AiMemberFactResponse
                {
                    EmployeeId = member.EmployeeId,
                    EmployeeName = member.Employee?.FullName ?? employee.FullName,
                    ProjectRequirementId = member.ProjectRequirementId,
                    RoleName = member.ProjectRequirement?.RoleName ?? string.Empty,
                    AllocatedHoursPerWeek = member.AllocatedHoursPerWeek,
                    IndividualScore = member.IndividualScore,
                    SkillScore = member.SkillScore,
                    AvailabilityScore = member.AvailabilityScore,
                    ExperienceScore = member.ExperienceScore,
                    DeadlineScore = member.DeadlineScore,
                    PeakUtilization = member.PeakUtilization,
                    Weeks = weekFacts
                });
            }

            return facts;
        }

        private static AiExplanationResponse BuildFallback(AiExplanationFactsResponse facts)
        {
            var memberInsights = facts.Members.Select(BuildMemberInsight).ToList();
            var workloadRisks = facts.Members.Select(BuildWorkloadRisk).ToList();
            var whyThisTeam = BuildWhyThisTeam(facts);
            var rankingReason = BuildRankingReason(facts);
            var considerations = BuildConsiderations(facts, workloadRisks);
            var explanation =
                $"{whyThisTeam} {rankingReason} " +
                string.Join(" ", workloadRisks.Select(r => r.Detail));

            return new AiExplanationResponse
            {
                ProjectId = 0,
                RecommendationId = 0,
                Source = "fallback",
                UsedFallback = true,
                Explanation = explanation.Trim(),
                WhyThisTeam = whyThisTeam,
                RankingReason = rankingReason,
                MemberInsights = memberInsights,
                WorkloadRisks = workloadRisks,
                ManagerConsiderations = considerations,
                Facts = facts
            };
        }

        private AiExplanationResponse MergeLlmExplanation(
            AiExplanationFactsResponse facts,
            AiExplanationResponse fallback,
            string llmJson)
        {
            var parsed = ParseLlmPayload(llmJson);
            if (parsed == null || string.IsNullOrWhiteSpace(parsed.Explanation))
            {
                fallback.UsedFallback = true;
                fallback.Source = "fallback";
                fallback.FallbackReason = "LLM returned an invalid explanation.";
                return fallback;
            }

            var insights = facts.Members.Select(member =>
            {
                var llmMember = parsed.MemberInsights?
                    .FirstOrDefault(item => item.EmployeeId == member.EmployeeId);
                var fallbackMember = fallback.MemberInsights.First(item => item.EmployeeId == member.EmployeeId);

                return new AiMemberInsightResponse
                {
                    EmployeeId = member.EmployeeId,
                    EmployeeName = member.EmployeeName,
                    RoleName = member.RoleName,
                    Strengths = CleanLines(llmMember?.Strengths, fallbackMember.Strengths),
                    Weaknesses = CleanLines(llmMember?.Weaknesses, fallbackMember.Weaknesses)
                };
            }).ToList();

            var risks = fallback.WorkloadRisks.Select(risk =>
            {
                var llmRisk = parsed.WorkloadRisks?
                    .FirstOrDefault(item => item.EmployeeId == risk.EmployeeId);
                if (!string.IsNullOrWhiteSpace(llmRisk?.Detail))
                {
                    risk.Detail = llmRisk.Detail.Trim();
                }

                return risk;
            }).ToList();

            return new AiExplanationResponse
            {
                Source = "llm",
                UsedFallback = false,
                Explanation = parsed.Explanation.Trim(),
                WhyThisTeam = FirstNonEmpty(parsed.WhyThisTeam, fallback.WhyThisTeam),
                RankingReason = FirstNonEmpty(parsed.RankingReason, fallback.RankingReason),
                MemberInsights = insights,
                WorkloadRisks = risks,
                ManagerConsiderations = CleanLines(parsed.ManagerConsiderations, fallback.ManagerConsiderations),
                Facts = facts
            };
        }

        private static LlmExplanationPayload? ParseLlmPayload(string llmJson)
        {
            var json = llmJson.Trim();
            if (json.StartsWith("```", StringComparison.Ordinal))
            {
                var firstLineBreak = json.IndexOf('\n');
                if (firstLineBreak >= 0)
                {
                    json = json[(firstLineBreak + 1)..];
                }

                var fence = json.LastIndexOf("```", StringComparison.Ordinal);
                if (fence >= 0)
                {
                    json = json[..fence];
                }
            }

            try
            {
                return JsonSerializer.Deserialize<LlmExplanationPayload>(json, JsonOptions);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static string BuildSystemPrompt()
        {
            return
                "You explain SmartSlot team recommendations for a project manager. " +
                "Write in English. " +
                "Use only the numbers and names in the provided JSON facts. " +
                "Do not invent scores, hours, ranks, employee names, or workload values. " +
                "Do not choose or replace team members. " +
                "Do not approve or reject the assignment. " +
                "Return a JSON object with keys: explanation, whyThisTeam, rankingReason, " +
                "memberInsights[{employeeId, strengths[], weaknesses[]}], " +
                "workloadRisks[{employeeId, detail}], managerConsiderations[]. " +
                "Keep each field concise and factual.";
        }

        private static string BuildUserPrompt(AiExplanationFactsResponse facts)
        {
            return
                "Explain in English why this team was recommended, the strengths and weaknesses of each member, " +
                "why it ranks where it does, workload risks, and what the manager should consider. " +
                "Facts JSON:\n" +
                JsonSerializer.Serialize(facts);
        }

        private static string BuildWhyThisTeam(AiExplanationFactsResponse facts)
        {
            var teamType = facts.IsPartialTeam ? "a partial team" : "a complete team";
            return
                $"Rank {facts.Rank} for project '{facts.ProjectName}' is {teamType}, " +
                $"with team score {facts.TotalScore:0.##} = average individual score {facts.AverageIndividualScore:0.##} " +
                $"and workload balance {facts.WorkloadBalanceScore:0.##}.";
        }

        private static string BuildRankingReason(AiExplanationFactsResponse facts)
        {
            if (facts.SiblingTeams.Count <= 1)
            {
                return "This is the only feasible option in this recommendation run.";
            }

            var others = facts.SiblingTeams
                .Where(t => t.Rank != facts.Rank)
                .Select(t => $"rank {t.Rank} scored {t.TotalScore:0.##}")
                .ToList();

            if (others.Count == 0)
            {
                return $"This team is rank {facts.Rank} with score {facts.TotalScore:0.##}.";
            }

            var tied = facts.SiblingTeams.Any(t => t.Rank != facts.Rank && t.TotalScore == facts.TotalScore);
            if (tied)
            {
                return
                    $"This team is rank {facts.Rank} with score {facts.TotalScore:0.##}. " +
                    $"Other options: {string.Join(", ", others)}. " +
                    "When total scores are equal, the Backend ranks by average individual score, then a stable employee order.";
            }

            return $"This team is rank {facts.Rank} with score {facts.TotalScore:0.##}, higher than {string.Join(", ", others)}.";
        }

        private static AiMemberInsightResponse BuildMemberInsight(AiMemberFactResponse member)
        {
            var strengths = new List<string>();
            var weaknesses = new List<string>();

            AddScoreInsight(strengths, weaknesses, "Skill", member.SkillScore);
            AddScoreInsight(strengths, weaknesses, "Availability", member.AvailabilityScore);
            AddScoreInsight(strengths, weaknesses, "Experience", member.ExperienceScore);
            AddScoreInsight(strengths, weaknesses, "Deadline", member.DeadlineScore);

            var peakAfter = member.Weeks.Count == 0
                ? member.PeakUtilization
                : member.Weeks.Max(w => w.UtilizationAfterAssignment);

            if (peakAfter >= 90)
            {
                weaknesses.Add($"Utilization after assignment is high at {peakAfter:0.##}%.");
            }
            else if (peakAfter <= 70)
            {
                strengths.Add($"Utilization after assignment is {peakAfter:0.##}%, so spare capacity remains.");
            }

            if (strengths.Count == 0)
            {
                strengths.Add($"Individual score {member.IndividualScore:0.##} still meets the mandatory requirements for role {member.RoleName}.");
            }

            return new AiMemberInsightResponse
            {
                EmployeeId = member.EmployeeId,
                EmployeeName = member.EmployeeName,
                RoleName = member.RoleName,
                Strengths = strengths,
                Weaknesses = weaknesses
            };
        }

        private static void AddScoreInsight(
            ICollection<string> strengths,
            ICollection<string> weaknesses,
            string label,
            decimal score)
        {
            if (score >= 85)
            {
                strengths.Add($"{label} score is {score:0.##}.");
            }
            else if (score < 70)
            {
                weaknesses.Add($"{label} score is only {score:0.##}.");
            }
        }

        private static AiWorkloadRiskResponse BuildWorkloadRisk(AiMemberFactResponse member)
        {
            var bottleneck = member.Weeks
                .OrderByDescending(w => w.UtilizationAfterAssignment)
                .ThenBy(w => w.AvailableHoursAfterAssignment)
                .FirstOrDefault();

            var peak = bottleneck?.UtilizationAfterAssignment ?? member.PeakUtilization;
            var availableAfter = bottleneck?.AvailableHoursAfterAssignment ?? 0;
            var severity = peak >= 90 || availableAfter < 4
                ? "high"
                : peak >= 75 || availableAfter < member.AllocatedHoursPerWeek
                    ? "medium"
                    : "low";

            var weekText = bottleneck == null
                ? "the working week could not be determined"
                : $"week {bottleneck.WeekStart:yyyy-MM-dd} to {bottleneck.WeekEnd:yyyy-MM-dd}";

            var detail = severity switch
            {
                "high" =>
                    $"{member.EmployeeName} ({member.RoleName}) has high workload risk: {weekText}, utilization after assignment {peak:0.##}%, {availableAfter:0.##} hours remaining.",
                "medium" =>
                    $"{member.EmployeeName} ({member.RoleName}) has medium workload risk: {weekText}, utilization after assignment {peak:0.##}%, {availableAfter:0.##} hours remaining.",
                _ =>
                    $"{member.EmployeeName} ({member.RoleName}) still has spare capacity: {weekText}, utilization after assignment {peak:0.##}%, {availableAfter:0.##} hours remaining."
            };

            return new AiWorkloadRiskResponse
            {
                EmployeeId = member.EmployeeId,
                EmployeeName = member.EmployeeName,
                RoleName = member.RoleName,
                Severity = severity,
                PeakUtilizationAfterAssignment = peak,
                BottleneckWeekStart = bottleneck?.WeekStart,
                BottleneckWeekEnd = bottleneck?.WeekEnd,
                BottleneckAvailableHoursAfterAssignment = availableAfter,
                Detail = detail
            };
        }

        private static IList<string> BuildConsiderations(
            AiExplanationFactsResponse facts,
            IReadOnlyCollection<AiWorkloadRiskResponse> risks)
        {
            var items = new List<string>
            {
                "Scores and hard constraints are calculated by the Backend. The Manager still approves, adjusts, or rejects the team."
            };

            if (facts.IsPartialTeam)
            {
                items.Add("This is a partial team, so it cannot be approved until headcount is complete.");
            }

            if (risks.Any(r => r.Severity == "high"))
            {
                items.Add("At least one member is near full capacity. Review allocated hours or change people before approving.");
            }

            if (facts.WorkloadBalanceScore < 80)
            {
                items.Add($"Workload balance {facts.WorkloadBalanceScore:0.##} shows that load is not even across members.");
            }

            return items;
        }

        private static IList<string> CleanLines(IEnumerable<string>? values, IList<string> fallback)
        {
            var cleaned = values?
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => v.Trim())
                .Distinct()
                .ToList();

            return cleaned is { Count: > 0 } ? cleaned : fallback;
        }

        private static string FirstNonEmpty(string? value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private sealed class LlmExplanationPayload
        {
            public string? Explanation { get; set; }
            public string? WhyThisTeam { get; set; }
            public string? RankingReason { get; set; }
            public List<LlmMemberInsightPayload>? MemberInsights { get; set; }
            public List<LlmWorkloadRiskPayload>? WorkloadRisks { get; set; }
            public List<string>? ManagerConsiderations { get; set; }
        }

        private sealed class LlmMemberInsightPayload
        {
            public int EmployeeId { get; set; }
            public List<string>? Strengths { get; set; }
            public List<string>? Weaknesses { get; set; }
        }

        private sealed class LlmWorkloadRiskPayload
        {
            public int EmployeeId { get; set; }
            public string? Detail { get; set; }
        }
    }
}
