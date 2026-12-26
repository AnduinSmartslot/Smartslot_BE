using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Employees
{
    public class SaveAvailabilityRequest
    {
        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Range(0.01, 168)]
        public decimal UnavailableHoursPerWeek { get; set; }

        [MaxLength(255)]
        public string? Reason { get; set; }
    }
}
