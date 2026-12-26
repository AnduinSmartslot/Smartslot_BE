using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Requirements
{
    public class CreateRequirementRequest
    {
        [Required]
        [MaxLength(100)]
        public string RoleName { get; set; } = string.Empty;

        [Range(1, 50)]
        public int RequiredHeadcount { get; set; }

        [Range(0.01, 168)]
        public decimal RequiredHoursPerWeek { get; set; }

        [Range(0, 80)]
        public decimal MinExperienceYears { get; set; }

        public bool IsMandatory { get; set; } = true;

        [MinLength(1)]
        public List<RequirementSkillRequest> Skills { get; set; } = new();
    }
}
