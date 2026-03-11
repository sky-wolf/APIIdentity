namespace IdentityApi.Models
{
    public class SystemRoles
    {
#nullable enable
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Name { get; set; } = string.Empty;

        public string? Kode { get; set; } = string.Empty;
#nullable disable
    }
}
