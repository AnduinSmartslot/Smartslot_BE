namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class EmployeeSkillResponse
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int ProficiencyLevel { get; set; }
        public decimal YearsOfExperience { get; set; }
    }
}
