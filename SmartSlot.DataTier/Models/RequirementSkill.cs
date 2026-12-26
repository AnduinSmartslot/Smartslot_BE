namespace SmartSlot.DataTier.Models
{
    public class RequirementSkill
    {
        public int Id { get; set; }
        public int ProjectRequirementId { get; set; }
        public int SkillId { get; set; }
        public int RequiredLevel { get; set; }
        public decimal Weight { get; set; }
        public bool IsMandatory { get; set; }

        public virtual ProjectRequirement ProjectRequirement { get; set; } = null!;
        public virtual Skill Skill { get; set; } = null!;
    }
}
