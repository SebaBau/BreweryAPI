using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace InterviewProject.API.Infrastructure.Authentication
{
    public static class AuthenticationExtensions
    {
        internal static IServiceCollection AddAuthenticationSettings(this IServiceCollection services)
        {
            services.AddAuthorization();

            services.AddAuthentication(x => 
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidAudience = "Audience",
                        ValidateAudience = true,
                        ValidateIssuer = false,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("KnPts$xz)'U)L2U=R>OBwH+\"zS9j-]gcYpO*T}NEd)V4GKMrr2@\"+.C7Umo1uT{"))
                    };
                });

            return services;
        }
    }
}
