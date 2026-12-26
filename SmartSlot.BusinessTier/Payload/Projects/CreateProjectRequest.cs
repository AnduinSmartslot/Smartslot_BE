using SmartSlot.DataTier.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Projects
{
    public class CreateProjectRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;

        public ProjectStatus Status { get; set; } = ProjectStatus.Draft;

        [Range(0.01, 99999999.99)]
        public decimal? EstimatedEffort { get; set; }
    }
}
