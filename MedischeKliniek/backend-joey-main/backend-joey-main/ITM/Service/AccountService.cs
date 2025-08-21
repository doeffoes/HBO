using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Lionsgate_setup.src.model.User;
using ITM.Interfaces;
using api.Dtos.Account;

namespace ITM.Service
{
    public class AccountService : IAccountService
    {
        private readonly ILoginRepository _loginRepository;

        public AccountService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        // Implement interface methods
        public async Task<AppUser?> GetLoginByUser(LoginDtos loginDto) =>
            await _loginRepository.GetLoginByUser(loginDto);

        public async Task<AppUser?> RegisterUser(AppUser appUser, string password) =>
            await _loginRepository.RegisterUser(appUser, password);

        public async Task<string> CreateSessionAsync(AppUser user) =>
            await _loginRepository.CreateSessionAsync(user);

        public async Task<UserType?> GetUserRoleBySessionId(string sessionId) =>
            await _loginRepository.GetUserRoleBySessionId(sessionId);
    }
}