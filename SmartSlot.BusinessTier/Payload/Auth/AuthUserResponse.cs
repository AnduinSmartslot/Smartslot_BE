using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Payload.Auth
{
    public class AuthUserResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public RecordStatus Status { get; set; }
    }
}
