using Microsoft.EntityFrameworkCore;
using UserProfileService.Infrastructure.Database;

namespace UserProfileService.API.Extensions
{
    public static class ExecuteMigration
    {
        public static async Task ApplyMigrationsAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<UserProfileDbContext>();
            await db.Database.MigrateAsync();
        }

    }
}
