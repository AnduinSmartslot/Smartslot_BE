using SmartSlot.DataTier.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class CreateEmployeeRequest
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string JobTitle { get; set; } = string.Empty;

        [Range(0.01, 168)]
        public decimal WeeklyCapacityHours { get; set; } = 40.00m;

        public RecordStatus Status { get; set; } = RecordStatus.Active;

        public List<EmployeeSkillRequest> Skills { get; set; } = new();
    }
}
