using SmartSlot.BusinessTier.Configuration;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;

namespace SmartSlot.BusinessTier.Scoring
{
    public class MatchingScoreCalculator
    {
        private readonly ScoringOptions _options;

        public MatchingScoreCalculator(ScoringOptions options)
        {
            _options = options;
        }

        public CandidateScore EvaluateCandidate(
            Employee employee,
            Project project,
            ProjectRequirement requirement,
            IReadOnlyCollection<EmployeeAvailability> availabilities,
            IReadOnlyCollection<ProjectAssignment> confirmedAssignments)
        {
            var score = new CandidateScore
            {
                EmployeeId = employee.Id,
                EmployeeName = employee.FullName,
                ProjectRequirementId = requirement.Id,
                RoleName = requirement.RoleName,
                AllocatedHoursPerWeek = requirement.RequiredHoursPerWeek
            };

            if (employee.Status != RecordStatus.Active)
            {
                return Ineligible(score, "Employee is inactive.");
            }

            var skillScore = CalculateSkillScore(employee, requirement, out var skillReason);
            if (skillReason != null)
            {
                return Ineligible(score, skillReason);
            }

            var experienceYears = CalculateExperienceYears(employee, requirement);
            if (experienceYears < requirement.MinExperienceYears)
            {
                return Ineligible(score, "Employee does not meet minimum experience.");
            }

            var weeklyAvailable = GetWeeklyAvailableHours(
                employee,
                project,
                availabilities,
                confirmedAssignments);

            if (weeklyAvailable.Count == 0)
            {
                return Ineligible(score, "Project has no working weeks.");
            }

            var minAvailable = weeklyAvailable.Min();
            if (minAvailable < requirement.RequiredHoursPerWeek)
            {
                return Ineligible(score, "Employee does not have enough available hours in every project week.");
            }

            var peakUtilization = CalculatePeakUtilization(
                employee,
                project,
                requirement.RequiredHoursPerWeek,
                availabilities,
                confirmedAssignments);

            if (peakUtilization > 100)
            {
                return Ineligible(score, "Assignment would exceed effective capacity.");
            }

            var availabilityScore = requirement.RequiredHoursPerWeek <= 0
                ? 0
                : Clamp(minAvailable / requirement.RequiredHoursPerWeek * 100);

            var experienceScore = requirement.MinExperienceYears <= 0
                ? 100
                : Clamp(experienceYears / requirement.MinExperienceYears * 100);

            var deadlineScore = weeklyAvailable.Average(hours =>
                requirement.RequiredHoursPerWeek <= 0
                    ? 0
                    : Clamp(hours / requirement.RequiredHoursPerWeek * 100));

            var individualScore = Clamp(
                _options.SkillWeight * skillScore +
                _options.AvailabilityWeight * availabilityScore +
                _options.ExperienceWeight * experienceScore +
                _options.DeadlineWeight * deadlineScore);

            score.SkillScore = Round(skillScore);
            score.AvailabilityScore = Round(availabilityScore);
            score.ExperienceScore = Round(experienceScore);
            score.DeadlineScore = Round(deadlineScore);
            score.IndividualScore = Round(individualScore);
            score.PeakUtilization = Round(Math.Min(100, peakUtilization));
            score.IsEligible = true;
            return score;
        }

        public TeamEvaluation EvaluateTeam(
            Project project,
            IReadOnlyCollection<ProjectRequirement> requirements,
            IReadOnlyCollection<CandidateScore> members,
            bool requireCompleteTeam)
        {
            var evaluation = new TeamEvaluation
            {
                Members = members.ToList()
            };

            if (members.Count == 0)
            {
                return Infeasible(evaluation, "Team has no members.");
            }

            if (members.Select(m => m.EmployeeId).Distinct().Count() != members.Count)
            {
                return Infeasible(evaluation, "An employee cannot be assigned to more than one role in the same team.");
            }

            if (members.Any(m => !m.IsEligible))
            {
                return Infeasible(evaluation, members.First(m => !m.IsEligible).IneligibleReason ?? "Team contains ineligible members.");
            }

            foreach (var requirement in requirements)
            {
                var assigned = members.Count(m => m.ProjectRequirementId == requirement.Id);
                if (assigned > requirement.RequiredHeadcount)
                {
                    return Infeasible(evaluation, $"Role {requirement.RoleName} exceeds required headcount.");
                }

                if (requireCompleteTeam && assigned != requirement.RequiredHeadcount)
                {
                    return Infeasible(evaluation, $"Role {requirement.RoleName} is missing members.");
                }
            }

            var requiredSlots = requirements.Sum(r => r.RequiredHeadcount);
            evaluation.IsPartialTeam = members.Count < requiredSlots;
            if (requireCompleteTeam && evaluation.IsPartialTeam)
            {
                return Infeasible(evaluation, "Team is missing required headcount.");
            }

            evaluation.AverageIndividualScore = Round(members.Average(m => m.IndividualScore));
            evaluation.WorkloadBalanceScore = Round(CalculateWorkloadBalance(members.Select(m => m.PeakUtilization)));
            evaluation.TotalScore = Round(
                _options.AverageIndividualWeight * evaluation.AverageIndividualScore +
                _options.WorkloadBalanceWeight * evaluation.WorkloadBalanceScore);
            evaluation.IsFeasible = true;
            evaluation.Explanation = BuildExplanation(project, evaluation);
            return evaluation;
        }

        private static decimal CalculateSkillScore(
            Employee employee,
            ProjectRequirement requirement,
            out string? reason)
        {
            reason = null;
            if (requirement.RequirementSkills.Count == 0)
            {
                reason = "Requirement has no skills.";
                return 0;
            }

            decimal weighted = 0;
            decimal totalWeight = 0;

            foreach (var requiredSkill in requirement.RequirementSkills)
            {
                var employeeSkill = employee.EmployeeSkills.FirstOrDefault(s => s.SkillId == requiredSkill.SkillId);
                var employeeLevel = employeeSkill?.ProficiencyLevel ?? 0;

                if (requiredSkill.IsMandatory && employeeLevel < requiredSkill.RequiredLevel)
                {
                    reason = $"Employee does not meet mandatory skill requirement for skill {requiredSkill.SkillId}.";
                    return 0;
                }

                var skillMatch = requiredSkill.RequiredLevel <= 0
                    ? 0
                    : Clamp(employeeLevel / (decimal)requiredSkill.RequiredLevel * 100);

                weighted += requiredSkill.Weight * skillMatch;
                totalWeight += requiredSkill.Weight;
            }

            return totalWeight <= 0 ? 0 : weighted / totalWeight;
        }

        private static decimal CalculateExperienceYears(Employee employee, ProjectRequirement requirement)
        {
            var requiredSkillIds = requirement.RequirementSkills.Select(s => s.SkillId).ToHashSet();
            var matched = employee.EmployeeSkills
                .Where(s => requiredSkillIds.Contains(s.SkillId))
                .Select(s => s.YearsOfExperience)
                .ToList();

            return matched.Count == 0 ? 0 : matched.Max();
        }

        private static List<decimal> GetWeeklyAvailableHours(
            Employee employee,
            Project project,
            IReadOnlyCollection<EmployeeAvailability> availabilities,
            IReadOnlyCollection<ProjectAssignment> confirmedAssignments)
        {
            return WorkloadCalculator.CalculateWeeks(
                    employee,
                    availabilities.Where(a => a.EmployeeId == employee.Id),
                    confirmedAssignments.Where(a => a.EmployeeId == employee.Id),
                    project.StartDate,
                    project.EndDate)
                .Select(w => w.AvailableHours)
                .ToList();
        }

        private static decimal CalculatePeakUtilization(
            Employee employee,
            Project project,
            decimal allocatedHours,
            IReadOnlyCollection<EmployeeAvailability> availabilities,
            IReadOnlyCollection<ProjectAssignment> confirmedAssignments)
        {
            var weeks = WorkloadCalculator.CalculateWeeks(
                employee,
                availabilities.Where(a => a.EmployeeId == employee.Id),
                confirmedAssignments.Where(a => a.EmployeeId == employee.Id),
                project.StartDate,
                project.EndDate);

            decimal peak = 0;
            foreach (var week in weeks)
            {
                if (week.EffectiveCapacityHours <= 0)
                {
                    return 101;
                }

                var utilization = (week.CommittedHours + allocatedHours) / week.EffectiveCapacityHours * 100;
                if (utilization > peak)
                {
                    peak = utilization;
                }
            }

            return peak;
        }

        private static decimal CalculateWorkloadBalance(IEnumerable<decimal> utilizationValues)
        {
            var values = utilizationValues.ToList();
            if (values.Count == 0)
            {
                return 0;
            }

            var avg = values.Average();
            var variance = values.Average(v => (v - avg) * (v - avg));
            var stdDev = (decimal)Math.Sqrt((double)variance);
            return Clamp(100 - Math.Min(100, stdDev));
        }

        private static string BuildExplanation(Project project, TeamEvaluation evaluation)
        {
            var memberLines = evaluation.Members
                .OrderBy(m => m.RoleName)
                .ThenBy(m => m.EmployeeName)
                .Select(m =>
                    $"{m.EmployeeName} as {m.RoleName}: individual {m.IndividualScore:0.##}, skill {m.SkillScore:0.##}, availability {m.AvailabilityScore:0.##}, experience {m.ExperienceScore:0.##}, deadline {m.DeadlineScore:0.##}, peak utilization {m.PeakUtilization:0.##}%.");

            var teamType = evaluation.IsPartialTeam ? "partial" : "complete";
            return $"Algorithmic recommendation for project '{project.Name}' ({teamType} team). Team score {evaluation.TotalScore:0.##} = average individual {evaluation.AverageIndividualScore:0.##} and workload balance {evaluation.WorkloadBalanceScore:0.##}. " +
                   string.Join(" ", memberLines);
        }

        private static CandidateScore Ineligible(CandidateScore score, string reason)
        {
            score.IsEligible = false;
            score.IneligibleReason = reason;
            return score;
        }

        private static TeamEvaluation Infeasible(TeamEvaluation evaluation, string reason)
        {
            evaluation.IsFeasible = false;
            evaluation.InfeasibleReason = reason;
            return evaluation;
        }

        private static decimal Clamp(decimal value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }

        private static decimal Round(decimal value)
        {
            return Math.Round(Clamp(value), 2);
        }
    }
}
