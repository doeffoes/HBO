using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Lionsgate_setup.src.model.User;
using api.Interfaces;
using api.Dtos;

namespace api.Service
{
    public class AccountService : IAccountService
    {
        private readonly ILoginRepository _loginRepository;

        public AccountService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }
        public async Task SignInUserAsync(HttpContext httpContext, AppUser user)
        {
            var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, user.UserName),
                            new Claim("UserType", user.UserType.ToString())
                        };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
        }

        public async Task<AppUser> LoginUser(LoginDtos loginDto)
        {
            var user = await _loginRepository.GetLoginByUser(loginDto);
            return user;
        }

        public async Task<string> CreateSession(AppUser user)
        {
            var token = await _loginRepository.CreateSessionAsync(user);
            return token;
        }

        public async Task<AppUser?> Register(AppUser appUser, string password)
        {
            var user = await _loginRepository.RegisterUser(appUser, password);
            return user;
        }
    }
}
