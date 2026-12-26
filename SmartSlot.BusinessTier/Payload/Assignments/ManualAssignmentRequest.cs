using SmartSlot.BusinessTier.Payload.Recommendations;
using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Assignments
{
    public class ManualAssignmentRequest
    {
        [MinLength(1)]
        public List<RecommendationMemberRequest> Members { get; set; } = new();

        public string? Note { get; set; }
    }
}
