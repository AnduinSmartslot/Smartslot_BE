using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Requirements
{
    public class RequirementSkillRequest
    {
        [Range(1, int.MaxValue)]
        public int SkillId { get; set; }

        [Range(1, 5)]
        public int RequiredLevel { get; set; }

        [Range(0.01, 100)]
        public decimal Weight { get; set; }

        public bool IsMandatory { get; set; } = true;
    }
}
