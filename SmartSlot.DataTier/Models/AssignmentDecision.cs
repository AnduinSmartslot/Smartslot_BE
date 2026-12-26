using SmartSlot.DataTier.Enums;

namespace SmartSlot.DataTier.Models
{
    public class AssignmentDecision
    {
        public int Id { get; set; }
        public int TeamRecommendationId { get; set; }
        public int ManagerId { get; set; }
        public DecisionType Decision { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual TeamRecommendation TeamRecommendation { get; set; } = null!;
        public virtual User Manager { get; set; } = null!;
    }
}
