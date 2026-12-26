namespace SmartSlot.BusinessTier.Payload.Requirements
{
    public class RequirementSkillResponse
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int RequiredLevel { get; set; }
        public decimal Weight { get; set; }
        public bool IsMandatory { get; set; }
    }
}
