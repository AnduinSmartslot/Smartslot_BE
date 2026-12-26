namespace SmartSlot.BusinessTier.Configuration
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "SmartSlot";
        public string Audience { get; set; } = "SmartSlot.Client";
        public string SecretKey { get; set; } = string.Empty;
        public int AccessTokenMinutes { get; set; } = 60;
    }
}
