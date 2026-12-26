namespace SmartSlot.BusinessTier.Scoring
{
    public class TeamEvaluation
    {
        public bool IsPartialTeam { get; set; }
        public bool IsFeasible { get; set; }
        public string? InfeasibleReason { get; set; }
        public decimal TotalScore { get; set; }
        public decimal AverageIndividualScore { get; set; }
        public decimal WorkloadBalanceScore { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public List<CandidateScore> Members { get; set; } = new();
    }
}
