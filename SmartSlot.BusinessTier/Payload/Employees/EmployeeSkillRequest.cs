using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class EmployeeSkillRequest
    {
        [Range(1, int.MaxValue)]
        public int SkillId { get; set; }

        [Range(1, 5)]
        public int ProficiencyLevel { get; set; }

        [Range(0, 80)]
        public decimal YearsOfExperience { get; set; }
    }
}
