using SmartSlot.DataTier.Enums;

namespace SmartSlot.DataTier.Models
{
    public class TeamRecommendation
    {
        public int Id { get; set; }
        public int RecommendationRunId { get; set; }
        public int? ParentRecommendationId { get; set; }
        public int Rank { get; set; }
        public bool IsPartialTeam { get; set; }
        public decimal TotalScore { get; set; }
        public decimal AverageIndividualScore { get; set; }
        public decimal WorkloadBalanceScore { get; set; }
        public string? Explanation { get; set; }
        public RecommendationStatus Status { get; set; } = RecommendationStatus.Suggested;
        public DateTime CreatedAt { get; set; }

        public virtual RecommendationRun RecommendationRun { get; set; } = null!;
        public virtual TeamRecommendation? ParentRecommendation { get; set; }
        public virtual ICollection<TeamRecommendation> ChildRecommendations { get; set; } = new List<TeamRecommendation>();
        public virtual ICollection<RecommendationMember> RecommendationMembers { get; set; } = new List<RecommendationMember>();
        public virtual ICollection<AssignmentDecision> AssignmentDecisions { get; set; } = new List<AssignmentDecision>();
        public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
    }
}
