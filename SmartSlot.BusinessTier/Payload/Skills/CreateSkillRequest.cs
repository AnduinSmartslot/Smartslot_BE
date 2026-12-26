using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Skills
{
    public class CreateSkillRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
