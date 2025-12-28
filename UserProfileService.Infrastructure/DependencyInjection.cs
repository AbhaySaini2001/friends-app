using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using UserProfileService.Infrastructure.Database;

namespace UserProfileService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {



            services.AddSingleton<NpgsqlDataSource>(sp =>
            {
                var dataSourceBuilder = new NpgsqlDataSourceBuilder(config.GetConnectionString("userprofiledb"));
                dataSourceBuilder.EnableDynamicJson(); // or UseJsonNet()
                return dataSourceBuilder.Build();
            });

            services.AddDbContext<UserProfileDbContext>((sp, options) =>
            {
                var dataSource = sp.GetRequiredService<NpgsqlDataSource>();
                options.UseNpgsql(dataSource);
            });

            //services.AddDbContext<UserProfileDbContext>(options =>
            //    options.UseNpgsql(config.GetConnectionString("userprofiledb")));

            return services;
        }
    }

}
