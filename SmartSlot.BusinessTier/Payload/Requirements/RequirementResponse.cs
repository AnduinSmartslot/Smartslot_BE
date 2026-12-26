namespace SmartSlot.BusinessTier.Payload.Requirements
{
    public class RequirementResponse
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int RequiredHeadcount { get; set; }
        public decimal RequiredHoursPerWeek { get; set; }
        public decimal MinExperienceYears { get; set; }
        public bool IsMandatory { get; set; }
        public IList<RequirementSkillResponse> Skills { get; set; } = new List<RequirementSkillResponse>();
    }
}
