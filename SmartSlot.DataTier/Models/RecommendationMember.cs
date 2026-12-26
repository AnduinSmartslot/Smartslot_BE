namespace SmartSlot.DataTier.Models
{
    public class RecommendationMember
    {
        public int Id { get; set; }
        public int TeamRecommendationId { get; set; }
        public int EmployeeId { get; set; }
        public int ProjectRequirementId { get; set; }
        public decimal AllocatedHoursPerWeek { get; set; }
        public decimal PeakUtilization { get; set; }
        public decimal IndividualScore { get; set; }
        public decimal SkillScore { get; set; }
        public decimal AvailabilityScore { get; set; }
        public decimal ExperienceScore { get; set; }
        public decimal DeadlineScore { get; set; }

        public virtual TeamRecommendation TeamRecommendation { get; set; } = null!;
        public virtual Employee Employee { get; set; } = null!;
        public virtual ProjectRequirement ProjectRequirement { get; set; } = null!;
    }
}
