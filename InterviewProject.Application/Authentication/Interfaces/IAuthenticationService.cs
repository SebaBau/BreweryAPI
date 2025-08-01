using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewProject.Application.Authentication.Interfaces
{
    public interface IAuthenticationService
    {
        string GenerateJwtToken(string username);
    }
}
