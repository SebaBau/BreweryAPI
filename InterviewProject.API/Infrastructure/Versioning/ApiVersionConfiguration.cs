using Asp.Versioning;
using Asp.Versioning.Builder;

namespace InterviewProject.API.Infrastructure.Versioning
{
    public static class ApiVersionConfiguration
    {
        internal static RouteGroupBuilder ConfigureApiVersions(WebApplication app)
        {
            ApiVersionSet apiVersionSet = app.NewApiVersionSet()
                .HasApiVersion(new ApiVersion(1))
                .ReportApiVersions()
                .Build();

            return app.MapGroup("api/v{apiVersion:apiVersion}").WithApiVersionSet(apiVersionSet);
        }
    }
}
