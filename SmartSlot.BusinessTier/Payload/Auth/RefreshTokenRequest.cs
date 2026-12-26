using System.ComponentModel.DataAnnotations;

namespace SmartSlot.BusinessTier.Payload.Auth
{
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
