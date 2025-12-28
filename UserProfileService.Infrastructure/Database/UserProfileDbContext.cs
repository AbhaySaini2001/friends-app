using Microsoft.EntityFrameworkCore;
using UserProfileService.Domain.Entities;

namespace UserProfileService.Infrastructure.Database
{
    public class UserProfileDbContext(DbContextOptions<UserProfileDbContext> options) : DbContext(options)
    {
        public DbSet<UserProfile> UserProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<UserProfile>().HasKey(x => x.Id);
            base.OnModelCreating(builder);

            builder.Entity<UserProfile>().Property(p => p.ExtraFields)
                   .HasColumnType("jsonb");
        }
    }

}
