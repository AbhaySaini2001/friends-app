using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace PostService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Add application services here
            services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;    
        }   
    }
}
