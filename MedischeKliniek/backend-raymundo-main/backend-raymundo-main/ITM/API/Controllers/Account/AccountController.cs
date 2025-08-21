/*
<summary>
Controller for managing account-related actions such as registration, login, logout, and session management.
</summary>
<param name="accountService">Service for handling account operations.</param>
*/
using DTOs.Login;
using DTOs.Register;
using Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Account
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAccountService accountService) : ControllerBase
    {
        private readonly IAccountService _accountService = accountService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newUser = await _accountService.RegisterUser(registerDTO);

            if (newUser == null)
                return BadRequest("Registration failed.");

            return Ok(newUser);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid model state", errors = ModelState.Values.SelectMany(v => v.Errors) });

            var tokenResponse = await _accountService.LoginUser(loginDto);
            if (tokenResponse == null)
                return Unauthorized(new { message = "Invalid username or password" });

            return Ok(tokenResponse);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logout successful" });
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetLoggedInUser()
        {
            var userDTO = await _accountService.GetLoggedInUser();

            if (userDTO == null)
                return NotFound();

            return Ok(userDTO);
        }


        [HttpGet("check-session")]
        public async Task<IActionResult> CheckSession()
        {
            var sessionId = Request.Cookies["SessionId"];
            if (string.IsNullOrEmpty(sessionId))
            {
                return Ok(false);
            }

            var role = await _accountService.GetUserRoleBySessionId(sessionId);
            if (string.IsNullOrEmpty(role))
            {
                return Ok(false);
            }

            return Ok(true);
        }
    }
}

