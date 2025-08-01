using InterviewProject.Application.Authentication.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace InterviewProject.Application.Authentication.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        public string GenerateJwtToken(string username)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("KnPts$xz)'U)L2U=R>OBwH+\"zS9j-]gcYpO*T}NEd)V4GKMrr2@\"+.C7Umo1uT{");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = "Audience",
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "Test") }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
