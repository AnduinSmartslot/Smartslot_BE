using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class AdjustRecommendationRequest
    {
        [MinLength(1)]
        public List<RecommendationMemberRequest> Members { get; set; } = new();

        public string? Note { get; set; }
    }
}
