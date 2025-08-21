using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using ITM.Dtos;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface IAuthenticationService
    {
        Task<(bool isValid, ErrorResponse error)> ValidateLoginRequest(LoginDtos loginDto);
        Task<(AppUser user, string token, string errorCode)> AuthenticateUser(LoginDtos loginDto);
        Task SetupUserAuthentication(HttpContext context, AppUser user, string token);
        object CreateLoginResponse(AppUser user);
    }
}