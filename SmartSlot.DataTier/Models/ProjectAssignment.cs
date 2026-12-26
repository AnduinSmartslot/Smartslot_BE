using SmartSlot.DataTier.Enums;

namespace SmartSlot.DataTier.Models
{
    public class ProjectAssignment
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
        public int ProjectRequirementId { get; set; }
        public int? TeamRecommendationId { get; set; }
        public decimal AllocatedHoursPerWeek { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public AssignmentStatus Status { get; set; } = AssignmentStatus.Proposed;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual Project Project { get; set; } = null!;
        public virtual Employee Employee { get; set; } = null!;
        public virtual ProjectRequirement ProjectRequirement { get; set; } = null!;
        public virtual TeamRecommendation? TeamRecommendation { get; set; }
    }
}
