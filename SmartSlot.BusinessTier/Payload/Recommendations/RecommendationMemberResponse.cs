namespace SmartSlot.BusinessTier.Payload.Recommendations
{
    public class RecommendationMemberResponse
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int ProjectRequirementId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public decimal AllocatedHoursPerWeek { get; set; }
        public decimal PeakUtilization { get; set; }
        public decimal IndividualScore { get; set; }
        public decimal SkillScore { get; set; }
        public decimal AvailabilityScore { get; set; }
        public decimal ExperienceScore { get; set; }
        public decimal DeadlineScore { get; set; }
    }
}
