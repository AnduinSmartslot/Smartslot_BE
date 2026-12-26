namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class EmployeeWorkloadResponse
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public IList<EmployeeWorkloadWeekResponse> Weeks { get; set; } = new List<EmployeeWorkloadWeekResponse>();
    }
}
