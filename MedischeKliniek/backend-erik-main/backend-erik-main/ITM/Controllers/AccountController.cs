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
        private readonly IAuthenticationService _authService;
        private readonly ISessionService _sessionService;
        private readonly IUserRegistrationService _registrationService;

        public AccountController(
            IAuthenticationService authService,
            ISessionService sessionService,
            IUserRegistrationService registrationService)
        {
            _authService = authService;
            _sessionService = sessionService;
            _registrationService = registrationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDtos loginDto)
        {
            try
            {
                var (isValid, error) = await _authService.ValidateLoginRequest(loginDto);
                if (!isValid)
                    return BadRequest(error);

                var (user, token, errorCode) = await _authService.AuthenticateUser(loginDto);
                if (user == null || token == null)
                {
                    return Unauthorized(new ErrorResponse
                    {
                        Code = errorCode,
                        Message = errorCode switch
                        {
                            "INVALID_CREDENTIALS" => "Username or password is incorrect",
                            "ACCOUNT_LOCKED" => "Account is locked due to multiple failed attempts",
                            "SESSION_ERROR" => "Unable to create session",
                            _ => "Authentication failed"
                        }
                    });
                }

                await _authService.SetupUserAuthentication(HttpContext, user, token);
                return Ok(_authService.CreateLoginResponse(user));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during login", details = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var (isValid, errors) = await _registrationService.ValidateRegistration(registerDto);
            if (!isValid)
                return BadRequest(new { message = "Invalid registration data", errors });

            var createdUser = await _registrationService.RegisterUser(registerDto.ToUserModel(), registerDto.Password!);
            if (createdUser == null)
                return BadRequest(new { message = "User registration failed. Username may already exist." });

            return Ok(new NewUserDtos { UserName = createdUser.UserName });
        }

        [HttpGet("check-session")]
        public IActionResult CheckSession()
        {
            return Ok(true);
        }
    }
}