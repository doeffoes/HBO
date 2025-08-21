using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Account;
using api.Interfaces;
using ITM.Service;
using ITM.Dtos;
using ITM.Interfaces;
using ITM.Mappers;
using Lionsgate_setup.src.model.Passwords;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITM.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDtos loginDto)
        {
            try
            {
                var validationResult = ValidateLoginRequest(loginDto);
                if (validationResult != null)
                    return validationResult;

                var (user, token) = await AuthenticateUser(loginDto);
                if (user == null || token == null)
                    return Unauthorized(new { message = "Invalid username or password" });

                SetAuthenticationCookie(token);

                return Ok(CreateLoginResponse(user));
            }
            catch (Exception ex)
            {
                return HandleLoginError(ex);
            }
        }

        private IActionResult ValidateLoginRequest(LoginDtos loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid model state", errors = ModelState.Values.SelectMany(v => v.Errors) });

            if (string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
                return BadRequest(new { message = "Username and password are required" });

            return null!;
        }

        private async Task<(AppUser user, string token)> AuthenticateUser(LoginDtos loginDto)
        {
            var user = await _accountService.GetLoginByUser(loginDto);
            if (user == null)
                // If the user is null, the login credentials are invalid
                return (null, null)!;

            var token = await _accountService.CreateSessionAsync(user);
            if (token == null)
                // If the token is null, the session could not be created
                return (null, null)!;

            return (user, token);
        }

        private void SetAuthenticationCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(7),
                SameSite = SameSiteMode.Strict
            };

            Response.Cookies.Append("SessionId", token, cookieOptions);
        }

        private object CreateLoginResponse(AppUser user)
        {
            return new
            {
                message = "Login successful",
                user = new NewUserDtos
                {
                    UserName = user.UserName
                }
            };
        }

        private IActionResult HandleLoginError(Exception ex)
        {
            // You could add logging here
            return StatusCode(500, new { message = "An error occurred during login", details = ex.Message });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdUser = await _accountService.RegisterUser(registerDto.ToUserModel(), registerDto.Password);

            if (createdUser == null)
            {
                return BadRequest(new { message = "User registration failed. Username may already exist." });
            }

            return Ok(new NewUserDtos
            {
                UserName = createdUser.UserName
            });
        }

        [HttpGet("check-session")]
        public async Task<IActionResult> CheckSession()
        {
            // Try to get the session ID from the cookie
            if (!Request.Cookies.TryGetValue("SessionId", out string? sessionId))
            {
                return Ok(false);
            }

            // Check if the session is valid using the login repository
            var userType = await _accountService.GetUserRoleBySessionId(sessionId);

            // If userType is null, the session is invalid or expired
            if (userType == null)
            {
                // Remove invalid session cookie
                Response.Cookies.Delete("SessionId");
                return Ok(false);
            }

            return Ok(true);
        }
    }
}