namespace SmartSlot.DataTier.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }

        public virtual ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
        public virtual ICollection<RequirementSkill> RequirementSkills { get; set; } = new List<RequirementSkill>();
    }
}
