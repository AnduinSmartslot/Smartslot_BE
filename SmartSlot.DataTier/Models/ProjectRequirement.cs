namespace SmartSlot.DataTier.Models
{
    public class ProjectRequirement
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int RequiredHeadcount { get; set; }
        public decimal RequiredHoursPerWeek { get; set; }
        public decimal MinExperienceYears { get; set; }
        public bool IsMandatory { get; set; } = true;

        public virtual Project Project { get; set; } = null!;
        public virtual ICollection<RequirementSkill> RequirementSkills { get; set; } = new List<RequirementSkill>();
        public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
        public virtual ICollection<RecommendationMember> RecommendationMembers { get; set; } = new List<RecommendationMember>();
    }
}
