using SmartSlot.DataTier.Enums;

namespace SmartSlot.DataTier.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Manager;
        public RecordStatus Status { get; set; } = RecordStatus.Active;
        public int FailedLoginCount { get; set; }
        public DateTime? LockoutEndAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<AssignmentDecision> AssignmentDecisions { get; set; } = new List<AssignmentDecision>();
        public virtual ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
