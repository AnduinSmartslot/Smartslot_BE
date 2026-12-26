namespace SmartSlot.BusinessTier.Configuration
{
    public class ScoringOptions
    {
        public const string SectionName = "Scoring";

        public string AlgorithmVersion { get; set; } = "v1.0.0";

        // Individual Matching Score weights (sum = 1.0)
        public decimal SkillWeight { get; set; } = 0.40m;
        public decimal AvailabilityWeight { get; set; } = 0.30m;
        public decimal ExperienceWeight { get; set; } = 0.20m;
        public decimal DeadlineWeight { get; set; } = 0.10m;

        // Team Matching Score weights (sum = 1.0)
        public decimal AverageIndividualWeight { get; set; } = 0.8824m;
        public decimal WorkloadBalanceWeight { get; set; } = 0.1176m;

        // Bounded Combination Search limits
        public int MaxCandidatesPerRole { get; set; } = 10;
        public int TopRecommendationsCount { get; set; } = 3;
    }
}
