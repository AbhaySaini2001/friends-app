using Microsoft.Extensions.DependencyInjection;
using UserProfileService.Application.UserProfiles.Queries;

namespace UserProfileService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(GetUserProfileByIdQuery).Assembly));

            return services;
        }
    }

}
