using InterviewProject.API.Infrastructure.Serilog;
using Serilog;

namespace InterviewProject.API.Infrastructure.Serilog
{
    public static class SerilogExtensions
    {
        internal static IServiceCollection AddSerilog(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSerilog(config => config
                .ReadFrom.Configuration(configuration));

            return services;
        }
    }
}
