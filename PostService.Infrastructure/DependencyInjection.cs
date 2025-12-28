using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PostService.Infrastructure.Database;
using PostService.Infrastructure.Database.Config;

namespace PostService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register MongoDB context

            services.AddSingleton<IMongoDatabase>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<MongoSettings>>().Value;
                var client = new MongoClient(configuration.GetConnectionString("userpostdb"));
                return client.GetDatabase("userpostdb");
            });

            services.AddSingleton<PostDbContext>(sp =>
            {
                var settings = configuration.GetSection("MongoDbSettings") as MongoSettings;
                return new PostDbContext(settings);
            });

            // Register repositories and other services
            // services.AddScoped<IPostRepository, PostRepository>();

            return services;    
        }   
    }
}
