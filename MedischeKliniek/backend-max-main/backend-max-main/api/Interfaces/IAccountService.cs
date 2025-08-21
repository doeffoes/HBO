using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using Lionsgate_setup.src.model.User;

namespace api.Interfaces
{
    public interface IAccountService
    {
        Task SignInUserAsync(HttpContext httpContext, AppUser user);
        Task<string> CreateSession(AppUser user);
        Task<AppUser?> LoginUser(LoginDtos loginDto);
        Task<AppUser?> Register(AppUser appUser, string password);
    }
}
