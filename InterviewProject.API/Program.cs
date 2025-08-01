using InterviewProject.Application.Infrastructure;
using InterviewProject.API.ExceptionHandlers;
using InterviewProject.API.Infrastructure.Serilog;
using Serilog;
using InterviewProject.API.Infrastructure.Versioning;
using InterviewProject.API.Endpoints;
using InterviewProject.API.Infrastructure.Swagger;
using InterviewProject.API.Infrastructure.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen()
    .AddHttpClient()
    .AddMemoryCache()
    .AddSwagger()
    .AddVersioning()
    .AddSerilog(builder.Configuration)
    .AddApplicationBindings()
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddAuthenticationSettings();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

RouteGroupBuilder routeGroupBuilder = ApiVersionConfiguration.ConfigureApiVersions(app);

routeGroupBuilder.MapBreweryEndpoints();
routeGroupBuilder.MapAuthenticationEndpoints();

app.UseExceptionHandler(_ => { });

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerLibrary();
}

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

app.Run();

