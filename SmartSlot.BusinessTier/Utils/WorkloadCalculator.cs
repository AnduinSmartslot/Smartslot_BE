using SmartSlot.BusinessTier.Payload.Employees;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;

namespace SmartSlot.BusinessTier.Utils
{
    public static class WorkloadCalculator
    {
        public static DateOnly StartOfWeek(DateOnly date)
        {
            var diff = ((int)date.DayOfWeek + 6) % 7;
            return date.AddDays(-diff);
        }

        public static IList<EmployeeWorkloadWeekResponse> CalculateWeeks(
            Employee employee,
            IEnumerable<EmployeeAvailability> availabilities,
            IEnumerable<ProjectAssignment> assignments,
            DateOnly fromDate,
            DateOnly toDate)
        {
            var weeks = new List<EmployeeWorkloadWeekResponse>();
            var weekStart = StartOfWeek(fromDate);
            var lastWeekStart = StartOfWeek(toDate);

            while (weekStart <= lastWeekStart)
            {
                var weekEnd = weekStart.AddDays(6);
                var unavailableHours = availabilities
                    .Where(a => a.StartDate <= weekEnd && a.EndDate >= weekStart)
                    .Sum(a => a.UnavailableHoursPerWeek);

                if (unavailableHours > employee.WeeklyCapacityHours)
                {
                    unavailableHours = employee.WeeklyCapacityHours;
                }

                var committedHours = assignments
                    .Where(a =>
                        a.Status == AssignmentStatus.Confirmed &&
                        a.StartDate <= weekEnd &&
                        a.EndDate >= weekStart)
                    .Sum(a => a.AllocatedHoursPerWeek);

                var effectiveCapacity = employee.WeeklyCapacityHours - unavailableHours;
                var availableHours = effectiveCapacity - committedHours;
                var utilization = effectiveCapacity <= 0
                    ? 0
                    : Math.Round(committedHours / effectiveCapacity * 100, 2);

                weeks.Add(new EmployeeWorkloadWeekResponse
                {
                    WeekStart = weekStart,
                    WeekEnd = weekEnd,
                    WeeklyCapacityHours = employee.WeeklyCapacityHours,
                    UnavailableHours = unavailableHours,
                    EffectiveCapacityHours = effectiveCapacity,
                    CommittedHours = committedHours,
                    AvailableHours = availableHours,
                    UtilizationPercent = utilization
                });

                weekStart = weekStart.AddDays(7);
            }

            return weeks;
        }
    }
}
