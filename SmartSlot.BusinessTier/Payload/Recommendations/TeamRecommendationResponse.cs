using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class TeamRecommendationResponse
    {
        public int Id { get; set; }
        public int RecommendationRunId { get; set; }
        public int ProjectId { get; set; }
        public int? ParentRecommendationId { get; set; }
        public int Rank { get; set; }
        public bool IsPartialTeam { get; set; }
        public decimal TotalScore { get; set; }
        public decimal AverageIndividualScore { get; set; }
        public decimal WorkloadBalanceScore { get; set; }
        public string? Explanation { get; set; }
        public RecommendationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public IList<RecommendationMemberResponse> Members { get; set; } = new List<RecommendationMemberResponse>();
    }
}
