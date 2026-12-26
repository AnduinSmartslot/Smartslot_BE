namespace SmartSlot.BusinessTier.Configuration
{
    public class AuthOptions
    {
        public const string SectionName = "Auth";

        public int MaxFailedLoginAttempts { get; set; } = 5;
        public int LockoutMinutes { get; set; } = 15;
        public int RefreshTokenDays { get; set; } = 7;
        public int ResetTokenMinutes { get; set; } = 30;
        public int MinPasswordLength { get; set; } = 6;
        public bool ReturnResetTokenInResponse { get; set; }
    }
}
