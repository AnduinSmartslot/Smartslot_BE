using SmartSlot.DataTier.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Users
{
    public class UpdateUserRequest
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public RecordStatus Status { get; set; }
    }
}
