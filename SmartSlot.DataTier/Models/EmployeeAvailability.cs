namespace SmartSlot.DataTier.Models
{
    public class EmployeeAvailability
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal UnavailableHoursPerWeek { get; set; }
        public string? Reason { get; set; }

        public virtual Employee Employee { get; set; } = null!;
    }
}
