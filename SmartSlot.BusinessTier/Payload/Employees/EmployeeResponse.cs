using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class EmployeeResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public decimal WeeklyCapacityHours { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public IList<EmployeeSkillResponse> Skills { get; set; } = new List<EmployeeSkillResponse>();
    }
}
