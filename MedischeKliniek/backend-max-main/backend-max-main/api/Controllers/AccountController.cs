using api.Dtos;
using api.Interfaces;
using ITM.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService, ILoginRepository loginRepository)
        {
            _accountService = accountService;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDtos loginDtos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _accountService.LoginUser(loginDtos);

            if (user == null)
                return Unauthorized("Invalid username or password");

            var token = await _accountService.CreateSession(user);

            if (token == null)
                return Unauthorized("Something went wrong while creating the session");

            await _accountService.SignInUserAsync(HttpContext, user);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(7)
            };

            Response.Cookies.Append("AuthToken", token, cookieOptions);

            return Ok(new NewUserDtos
            {
                UserName = user.UserName,
                Token = token
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdUser = await _accountService.Register(registerDto.ToUserModel(), registerDto.Password);

            return Ok(new NewUserDtos
            {
                UserName = createdUser!.UserName,
            });
        }



        [HttpGet("check-session")]
        public IActionResult CheckSession()
        {
            if (HttpContext.Items.ContainsKey("UserType"))
            {
                return Ok(true);
            }
            return Ok(false);
        }
    }
}
