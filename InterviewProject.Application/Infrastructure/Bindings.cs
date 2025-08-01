using InterviewProject.Application.Authentication.Interfaces;
using InterviewProject.Application.Authentication.Services;
using InterviewProject.Application.Breweries.Interfaces;
using InterviewProject.Application.Breweries.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InterviewProject.Application.Infrastructure
{
    public static class Bindings
    {
        public static IServiceCollection AddApplicationBindings(this IServiceCollection services)
        {
            AddServices(services);

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IBreweryService, BreweryService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();

            return services;
        }
    }
}
