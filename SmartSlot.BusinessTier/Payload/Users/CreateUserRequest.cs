using SmartSlot.DataTier.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Users
{
    public class CreateUserRequest
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Manager;
    }
}
