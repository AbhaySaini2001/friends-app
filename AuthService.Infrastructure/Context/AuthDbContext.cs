using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Context
{
    public class AuthDbContext(DbContextOptions<AuthDbContext> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
    {
        public DbSet<UserActionLog> UserActionLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Rename Identity tables
            builder.Entity<User>().ToTable("UserMaster");
            builder.Entity<IdentityRole>().ToTable("RoleMaster");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoleMaster");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaimMaster");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLoginMaster");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaimMaster");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokenMaster");
        }
    }
}
