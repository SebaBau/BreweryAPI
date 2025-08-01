using InterviewProject.Application.Authentication.DTOs;
using InterviewProject.Application.Authentication.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InterviewProject.API.Endpoints
{
    public static class AuthenticationEndpoints
    {
        public static void MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/Login", async (
                [FromServices] IAuthenticationService authenticationService, 
                [FromBody] UserLoginDto user) => 
            {
                if (user.Username == "Test" && user.Password == "Test")
                {
                    var token = authenticationService.GenerateJwtToken(user.Username);
                    return Results.Ok(token);
                }
                return Results.Unauthorized();
            })
                .AllowAnonymous()
                .MapToApiVersion(1)
                .WithOpenApi();
        }
    }
}
