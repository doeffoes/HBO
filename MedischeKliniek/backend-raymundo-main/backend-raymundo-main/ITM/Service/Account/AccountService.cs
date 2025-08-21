using System.Security.Claims;
using DTOs.Login;
using DTOs.NewUser;
using DTOs.Register;
using DTOs.Token;
using DTOs.User;
using Helpers;
using Microsoft.AspNetCore.Http;
using Service.Interfaces;

namespace Service.Account
{
    public class AccountService(IUserService userService, ISessionService sessionService, IHttpContextAccessor httpContextAccessor) : IAccountService
    {
        private readonly IUserService _userService = userService;
        private readonly ISessionService _sessionService = sessionService;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task<UserDTO?> GetLoginByUser(LoginDTO loginDto)
        {
            var user = await _userService.LoginUser(loginDto);
            return user != null ? MappingHelper.MapToUserDTO(user) : null;
        }

        public async Task<NewUserDTO?> RegisterUser(RegisterDTO registerDTO)
        {
            if (registerDTO == null || string.IsNullOrEmpty(registerDTO.UserName) || string.IsNullOrEmpty(registerDTO.Password))
                return null;

            var userModel = MappingHelper.MapToUser(registerDTO);
            var createdUser = await _userService.RegisterUser(userModel, registerDTO.Password);
            return createdUser != null ? MappingHelper.MapToNewUserDTO(createdUser) : null;
        }

        public async Task<string?> CreateSession(UserDTO user)
        {
            var userModel = MappingHelper.MapToUserFromDTO(user);
            return await _sessionService.CreateSession(userModel);
        }

        public async Task<string?> GetUserRoleBySessionId(string sessionId)
        {
            return await _sessionService.GetUserRoleBySessionId(sessionId);
        }

        public async Task<TokenResponse?> LoginUser(LoginDTO loginDto)
        {
            var userData = await _userService.LoginUser(loginDto);
            if (userData == null)
            {
                return null;
            }

            var token = await _sessionService.CreateSession(userData);
            if (token == null)
            {
                return null;
            }
            return new TokenResponse { Token = token };
        }

        public async Task<UserDTO?> GetLoggedInUser()
        {
            var userName = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                return null;
            }

            var user = await _userService.LoginUser(new LoginDTO { Username = userName, Password = string.Empty });
            return user != null ? MappingHelper.MapToUserDTO(user) : null;
        }
    }
}