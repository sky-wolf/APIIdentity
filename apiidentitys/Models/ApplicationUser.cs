namespace IdentityApi.Models
{
    public class ApplicationUser
    {
#nullable enable
        public Guid? Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public byte[]? PasswordHash { get; set; } = new byte[32];
        public byte[]? PasswordSalt { get; set; } = new byte[32];
        public string? RefrechToken { get; set; } = string.Empty;
        public string? VerificationToken { get; set; } = string.Empty;
        public bool? EmailConfirmed { get; set; } = false;
        public DateTime? VerifiedAt { get; set; } = null;
        public string? PasswordResetToken { get; set; } = string.Empty;
        public DateTime? ResetTokenExpiresAt { get; set; } = null;
#nullable disable
    }
}
