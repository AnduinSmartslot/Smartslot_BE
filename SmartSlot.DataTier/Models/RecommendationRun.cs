using SmartSlot.DataTier.Enums;

namespace SmartSlot.DataTier.Models
{
    public class RecommendationRun
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string AlgorithmVersion { get; set; } = "v1.0.0";
        public DateTime CreatedAt { get; set; }
        public RecommendationRunStatus Status { get; set; } = RecommendationRunStatus.Completed;
        public string InputSnapshot { get; set; } = "{}";

        public virtual Project Project { get; set; } = null!;
        public virtual ICollection<TeamRecommendation> TeamRecommendations { get; set; } = new List<TeamRecommendation>();
    }
}
