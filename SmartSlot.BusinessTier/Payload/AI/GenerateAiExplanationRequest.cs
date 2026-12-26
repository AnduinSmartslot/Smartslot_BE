using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.AI
{
    public class GenerateAiExplanationRequest
    {
        [Range(1, int.MaxValue)]
        public int RecommendationId { get; set; }
    }
}
