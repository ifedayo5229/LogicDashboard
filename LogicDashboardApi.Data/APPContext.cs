using LogicDashboardApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogicDashboardApi.Data
{
    public class APPContext : DbContext
    {
        public APPContext(DbContextOptions<APPContext> options)
       : base(options)
        {
        }


        public DbSet<AppUser> AppUsers { get; set; }

        public DbSet<Function> Functions { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<LoginAttemptLog> LoginAttemptLogs { get; set; }

        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }

        public DbSet<LoginToken> LoginTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            FilterQuery(builder);
            IndexFields(builder);
        }

        private void IndexFields(ModelBuilder builder)
        {
        }

        private void FilterQuery(ModelBuilder builder)
        {
        }
    }
}
