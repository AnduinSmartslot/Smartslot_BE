namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class SimulatedTeamResponse
    {
        public int ProjectId { get; set; }
        public int? SourceRecommendationId { get; set; }
        public bool IsPartialTeam { get; set; }
        public bool IsFeasible { get; set; }
        public string? InfeasibleReason { get; set; }
        public decimal TotalScore { get; set; }
        public decimal AverageIndividualScore { get; set; }
        public decimal WorkloadBalanceScore { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public IList<RecommendationMemberResponse> Members { get; set; } = new List<RecommendationMemberResponse>();
    }
}
