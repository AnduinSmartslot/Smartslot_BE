using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class RecommendationMemberRequest
    {
        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProjectRequirementId { get; set; }
    }
}
