using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace AuthService.API.Extensions
{
    public static class ExecuteMigration
    {

        public static async Task ConfigureDatabase(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();   
            var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();  

            // Ensure the database is created
            await EnsureDatabaseAsync(dbContext);
            // Run migrations
            await RunMigrationAsync(dbContext);
        }

        public static async Task ConfigureDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<AuthDbContext>>();

            try
            {
                var strategy = dbContext.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    var dbCreator = dbContext.GetService<IRelationalDatabaseCreator>();

                    if (!await dbCreator.ExistsAsync())
                    {
                        logger.LogInformation("Database does not exist. Creating database...");
                        await dbCreator.CreateAsync();
                    }

                    if ((await dbContext.Database.GetPendingMigrationsAsync()).Any())
                    {
                        logger.LogInformation("Applying pending migrations...");
                        await dbContext.Database.MigrateAsync();
                        logger.LogInformation("Migrations applied successfully.");
                    }
                    else
                    {
                        logger.LogInformation("No pending migrations.");
                    }
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while applying migrations.");
                throw;
            }
        }

        private static async Task EnsureDatabaseAsync(AuthDbContext dbContext)
        {
            var dbCreator = dbContext.GetService<IRelationalDatabaseCreator>(); 

            var strategy = dbContext.Database.CreateExecutionStrategy(); 
            await strategy.ExecuteAsync(async () =>
            {
                if (!await dbCreator.ExistsAsync())
                {
                    await dbCreator.CreateAsync();
                }
            }); 
        }   

        private static async Task RunMigrationAsync(AuthDbContext dbContext)
        {
            var strategy = dbContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await dbContext.Database.BeginTransactionAsync();
                await dbContext.Database.MigrateAsync();
                await transaction.CommitAsync();
            });
        }
    }
}
