namespace IdentityApi.Models
{
    public sealed class JwtOptions
    {
#nullable enable
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public int ExpiryInMinutes { get; set; } = 5;
#nullable disable
    }
}
