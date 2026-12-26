using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class RecommendationRunResponse
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string AlgorithmVersion { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public RecommendationRunStatus Status { get; set; }
        public IList<TeamRecommendationResponse> Recommendations { get; set; } = new List<TeamRecommendationResponse>();
    }
}
