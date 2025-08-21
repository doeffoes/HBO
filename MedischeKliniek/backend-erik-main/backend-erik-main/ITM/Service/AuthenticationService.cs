using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Dtos.Account;
using ITM.Interfaces;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using api.Interfaces;
using ITM.Dtos;

namespace ITM.Service
{
    public class AuthenticationService : Interfaces.IAuthenticationService
    {
        private readonly IAuthenticationRepository _authRepository;
        private readonly ISessionService _sessionService;

        public AuthenticationService(
            IAuthenticationRepository authRepository,
            ISessionService sessionService)
        {
            _authRepository = authRepository;
            _sessionService = sessionService;
        }
        public Task<(bool isValid, ErrorResponse error)> ValidateLoginRequest(LoginDtos loginDto)
        {
            if (loginDto == null)
            {
                return Task.FromResult((false, new ErrorResponse
                {
                    Code = "INVALID_REQUEST",
                    Message = "Invalid login request",
                    Errors = ["Login request cannot be null"]
                }));
            }

            if (string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
            {
                return Task.FromResult((false, new ErrorResponse
                {
                    Code = "MISSING_CREDENTIALS",
                    Message = "Username and password are required",
                    Errors = ["Username and password cannot be empty"]
                }));
            }
            return Task.FromResult<(bool, ErrorResponse)>((true, null!));
        }

        public async Task<(AppUser user, string token, string errorCode)> AuthenticateUser(LoginDtos loginDto)
        {
            var user = await _authRepository.GetLoginByUser(loginDto);
            if (user == null)
                return (null!, null!, "INVALID_CREDENTIALS");

            var token = await _sessionService.CreateSessionAsync(user);
            if (string.IsNullOrEmpty(token))
                return (null!, null!, "SESSION_ERROR");

            return (user!, token!, null!);
        }
        public async Task SetupUserAuthentication(HttpContext context, AppUser user, string token)
        {
            var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.NameIdentifier, user.BSN.ToString()), // !BSN can be removed
            new("UserType", user.UserType.ToString())
        };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                AllowRefresh = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
                IsPersistent = true,
            };

            await context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(7),
                SameSite = SameSiteMode.Strict
            };

            context.Response.Cookies.Append("SessionId", token, cookieOptions);
        }

        public object CreateLoginResponse(AppUser user)
        {
            return new
            {
                message = "Login successful",
                user = new NewUserDtos
                {
                    UserName = user.UserName,
                }
            };
        }
    }
}