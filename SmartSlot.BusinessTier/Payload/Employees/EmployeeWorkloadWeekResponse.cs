namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class EmployeeWorkloadWeekResponse
    {
        public DateOnly WeekStart { get; set; }
        public DateOnly WeekEnd { get; set; }
        public decimal WeeklyCapacityHours { get; set; }
        public decimal UnavailableHours { get; set; }
        public decimal EffectiveCapacityHours { get; set; }
        public decimal CommittedHours { get; set; }
        public decimal AvailableHours { get; set; }
        public decimal UtilizationPercent { get; set; }
    }
}
