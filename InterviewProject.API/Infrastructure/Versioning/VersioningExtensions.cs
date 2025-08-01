using Asp.Versioning;

namespace InterviewProject.API.Infrastructure.Versioning
{
    public static class VersioningExtensions
    {
        internal static IServiceCollection AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(setup =>
            {
                setup.DefaultApiVersion = new ApiVersion(1);
                setup.ReportApiVersions = true;
                setup.AssumeDefaultVersionWhenUnspecified = true;
                setup.ApiVersionReader = new UrlSegmentApiVersionReader();
            }).AddApiExplorer(setup =>
            {
                setup.GroupNameFormat = "'v'V";
                setup.SubstituteApiVersionInUrl = true;
            });

            return services;
        }
    }
}
