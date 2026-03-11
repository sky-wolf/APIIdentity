using IdentityApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace IdentityApi.Data
{
    public class APIDbContext : DbContext
    {
        public APIDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<SystemRoles> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

#if DEBUG
            optionsBuilder.LogTo(Console.WriteLine);
#endif
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<SystemRoles>().HasData(SystemRoles());

        }

        private List<SystemRoles> SystemRoles()
        {
            List<SystemRoles> roles = new List<SystemRoles>();

            //roles.Add(new SystemRoles { Name = "administrator" });
            //roles.Add(new SystemRoles { Name = "organisatör" });
            //roles.Add(new SystemRoles { Name = "user" });

            return roles;
        }

    }
}
