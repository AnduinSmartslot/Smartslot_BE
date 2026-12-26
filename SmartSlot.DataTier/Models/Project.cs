using SmartSlot.DataTier.Enums;

namespace SmartSlot.DataTier.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;
        public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
        public decimal? EstimatedEffort { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<ProjectRequirement> ProjectRequirements { get; set; } = new List<ProjectRequirement>();
        public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
        public virtual ICollection<RecommendationRun> RecommendationRuns { get; set; } = new List<RecommendationRun>();
    }
}
