using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class SimulateRecommendationRequest
    {
        [MinLength(1)]
        public List<RecommendationMemberRequest> Members { get; set; } = new();
    }
}
