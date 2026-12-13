namespace BookStore.Infrastructure.Security
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";
        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = "BookStore.API";
        public string Audience { get; set; } = "BookStore.Client";
        public int ExpirationMinutes { get; set; } = 1440;
    }
}
