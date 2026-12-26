using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Payload.Assignments
{
    public class ProjectAssignmentResponse
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int ProjectRequirementId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int? TeamRecommendationId { get; set; }
        public decimal AllocatedHoursPerWeek { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public AssignmentStatus Status { get; set; }
    }
}
