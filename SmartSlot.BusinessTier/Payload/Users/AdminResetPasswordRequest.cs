using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Users
{
    public class AdminResetPasswordRequest
    {
        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
