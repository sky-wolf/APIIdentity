namespace IdentityApi.Models
{
    public class UserRole
    {
#nullable enable
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RoleId { get; set; }
        public Guid UserId { get; set; }
#nullable disable
    }
}
