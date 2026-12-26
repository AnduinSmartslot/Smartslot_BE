using SmartSlot.BusinessTier.Configuration;
using SmartSlot.DataTier.Models;

namespace SmartSlot.BusinessTier.Scoring
{
    public class TeamOptimizationEngine
    {
        private const int MaxEvaluations = 8000;
        private readonly ScoringOptions _options;
        private readonly MatchingScoreCalculator _calculator;

        public TeamOptimizationEngine(ScoringOptions options, MatchingScoreCalculator calculator)
        {
            _options = options;
            _calculator = calculator;
        }

        public IReadOnlyDictionary<int, List<CandidateScore>> FilterCandidates(
            Project project,
            IReadOnlyCollection<ProjectRequirement> requirements,
            IReadOnlyCollection<Employee> employees,
            IReadOnlyCollection<EmployeeAvailability> availabilities,
            IReadOnlyCollection<ProjectAssignment> confirmedAssignments)
        {
            var result = new Dictionary<int, List<CandidateScore>>();

            foreach (var requirement in requirements)
            {
                var ranked = employees
                    .Select(employee => _calculator.EvaluateCandidate(
                        employee,
                        project,
                        requirement,
                        availabilities,
                        confirmedAssignments))
                    .Where(score => score.IsEligible)
                    .OrderByDescending(score => score.IndividualScore)
                    .ThenBy(score => score.EmployeeId)
                    .Take(_options.MaxCandidatesPerRole)
                    .ToList();

                result[requirement.Id] = ranked;
            }

            return result;
        }

        public List<TeamEvaluation> FindTopTeams(
            Project project,
            IReadOnlyList<ProjectRequirement> requirements,
            IReadOnlyDictionary<int, List<CandidateScore>> candidatesByRequirement)
        {
            var completeTeams = SearchTeams(project, requirements, candidatesByRequirement, requireCompleteTeam: true);
            if (completeTeams.Count > 0)
            {
                return Rank(completeTeams, isPartial: false);
            }

            var partialTeams = SearchTeams(project, requirements, candidatesByRequirement, requireCompleteTeam: false);
            return Rank(partialTeams, isPartial: true);
        }

        private List<TeamEvaluation> SearchTeams(
            Project project,
            IReadOnlyList<ProjectRequirement> requirements,
            IReadOnlyDictionary<int, List<CandidateScore>> candidatesByRequirement,
            bool requireCompleteTeam)
        {
            var results = new List<TeamEvaluation>();
            var evaluations = 0;
            Search(
                project,
                requirements,
                candidatesByRequirement,
                requireCompleteTeam,
                requirementIndex: 0,
                usedEmployeeIds: new HashSet<int>(),
                currentMembers: new List<CandidateScore>(),
                results,
                ref evaluations);
            return results;
        }

        private void Search(
            Project project,
            IReadOnlyList<ProjectRequirement> requirements,
            IReadOnlyDictionary<int, List<CandidateScore>> candidatesByRequirement,
            bool requireCompleteTeam,
            int requirementIndex,
            HashSet<int> usedEmployeeIds,
            List<CandidateScore> currentMembers,
            List<TeamEvaluation> results,
            ref int evaluations)
        {
            if (evaluations >= MaxEvaluations)
            {
                return;
            }

            if (requirementIndex >= requirements.Count)
            {
                evaluations++;
                var evaluation = _calculator.EvaluateTeam(project, requirements, currentMembers, requireCompleteTeam);
                if (evaluation.IsFeasible)
                {
                    results.Add(evaluation);
                }
                return;
            }

            var requirement = requirements[requirementIndex];
            var available = candidatesByRequirement.GetValueOrDefault(requirement.Id, new List<CandidateScore>())
                .Where(c => !usedEmployeeIds.Contains(c.EmployeeId))
                .ToList();

            var maxPick = Math.Min(requirement.RequiredHeadcount, available.Count);
            var minPick = requireCompleteTeam ? requirement.RequiredHeadcount : 0;

            if (requireCompleteTeam && available.Count < requirement.RequiredHeadcount)
            {
                return;
            }

            for (var pick = maxPick; pick >= minPick; pick--)
            {
                foreach (var combination in Combinations(available, pick))
                {
                    foreach (var member in combination)
                    {
                        usedEmployeeIds.Add(member.EmployeeId);
                        currentMembers.Add(member);
                    }

                    Search(
                        project,
                        requirements,
                        candidatesByRequirement,
                        requireCompleteTeam,
                        requirementIndex + 1,
                        usedEmployeeIds,
                        currentMembers,
                        results,
                        ref evaluations);

                    foreach (var member in combination)
                    {
                        usedEmployeeIds.Remove(member.EmployeeId);
                        currentMembers.Remove(member);
                    }

                    if (evaluations >= MaxEvaluations)
                    {
                        return;
                    }
                }
            }
        }

        private List<TeamEvaluation> Rank(List<TeamEvaluation> teams, bool isPartial)
        {
            return teams
                .Where(t => t.IsPartialTeam == isPartial)
                .OrderByDescending(t => t.TotalScore)
                .ThenByDescending(t => t.AverageIndividualScore)
                .ThenBy(t => string.Join(",", t.Members.Select(m => m.EmployeeId).OrderBy(id => id)))
                .Take(_options.TopRecommendationsCount)
                .ToList();
        }

        private static IEnumerable<List<CandidateScore>> Combinations(IReadOnlyList<CandidateScore> source, int pick)
        {
            if (pick == 0)
            {
                yield return new List<CandidateScore>();
                yield break;
            }

            var indexes = Enumerable.Range(0, pick).ToArray();
            while (true)
            {
                yield return indexes.Select(i => source[i]).ToList();

                var cursor = pick - 1;
                while (cursor >= 0 && indexes[cursor] == source.Count - pick + cursor)
                {
                    cursor--;
                }

                if (cursor < 0)
                {
                    yield break;
                }

                indexes[cursor]++;
                for (var i = cursor + 1; i < pick; i++)
                {
                    indexes[i] = indexes[i - 1] + 1;
                }
            }
        }
    }
}
