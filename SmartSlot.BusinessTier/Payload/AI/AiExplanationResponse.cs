namespace SmartSlot.BusinessTier.Payload.AI
{
    public class AiExplanationResponse
    {
        public int ProjectId { get; set; }
        public int RecommendationId { get; set; }
        public string Source { get; set; } = "fallback";
        public bool UsedFallback { get; set; }
        public string? FallbackReason { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public string WhyThisTeam { get; set; } = string.Empty;
        public string RankingReason { get; set; } = string.Empty;
        public IList<AiMemberInsightResponse> MemberInsights { get; set; } = new List<AiMemberInsightResponse>();
        public IList<AiWorkloadRiskResponse> WorkloadRisks { get; set; } = new List<AiWorkloadRiskResponse>();
        public IList<string> ManagerConsiderations { get; set; } = new List<string>();
        public AiExplanationFactsResponse Facts { get; set; } = new();
    }

    public class AiMemberInsightResponse
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public IList<string> Strengths { get; set; } = new List<string>();
        public IList<string> Weaknesses { get; set; } = new List<string>();
    }

    public class AiWorkloadRiskResponse
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string Severity { get; set; } = "low";
        public decimal PeakUtilizationAfterAssignment { get; set; }
        public DateOnly? BottleneckWeekStart { get; set; }
        public DateOnly? BottleneckWeekEnd { get; set; }
        public decimal BottleneckAvailableHoursAfterAssignment { get; set; }
        public string Detail { get; set; } = string.Empty;
    }

    public class AiExplanationFactsResponse
    {
        public string ProjectName { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int Rank { get; set; }
        public bool IsPartialTeam { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalScore { get; set; }
        public decimal AverageIndividualScore { get; set; }
        public decimal WorkloadBalanceScore { get; set; }
        public string AlgorithmVersion { get; set; } = string.Empty;
        public string AlgorithmicExplanation { get; set; } = string.Empty;
        public IList<AiRequirementFactResponse> Requirements { get; set; } = new List<AiRequirementFactResponse>();
        public IList<AiMemberFactResponse> Members { get; set; } = new List<AiMemberFactResponse>();
        public IList<AiSiblingTeamFactResponse> SiblingTeams { get; set; } = new List<AiSiblingTeamFactResponse>();
    }

    public class AiRequirementFactResponse
    {
        public int RequirementId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int RequiredHeadcount { get; set; }
        public decimal RequiredHoursPerWeek { get; set; }
        public decimal MinExperienceYears { get; set; }
    }

    public class AiMemberFactResponse
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int ProjectRequirementId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public decimal AllocatedHoursPerWeek { get; set; }
        public decimal IndividualScore { get; set; }
        public decimal SkillScore { get; set; }
        public decimal AvailabilityScore { get; set; }
        public decimal ExperienceScore { get; set; }
        public decimal DeadlineScore { get; set; }
        public decimal PeakUtilization { get; set; }
        public IList<AiMemberWeekFactResponse> Weeks { get; set; } = new List<AiMemberWeekFactResponse>();
    }

    public class AiMemberWeekFactResponse
    {
        public DateOnly WeekStart { get; set; }
        public DateOnly WeekEnd { get; set; }
        public decimal EffectiveCapacityHours { get; set; }
        public decimal CommittedHours { get; set; }
        public decimal AvailableHoursBeforeAssignment { get; set; }
        public decimal AvailableHoursAfterAssignment { get; set; }
        public decimal UtilizationAfterAssignment { get; set; }
    }

    public class AiSiblingTeamFactResponse
    {
        public int RecommendationId { get; set; }
        public int Rank { get; set; }
        public bool IsPartialTeam { get; set; }
        public decimal TotalScore { get; set; }
        public decimal AverageIndividualScore { get; set; }
        public decimal WorkloadBalanceScore { get; set; }
        public IList<string> MemberNames { get; set; } = new List<string>();
    }
}
