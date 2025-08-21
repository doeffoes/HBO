using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Account;
using ITM.Interfaces;
using Lionsgate_setup.src.model.Session;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Identity;

namespace ITM.Repository
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly IPasswordHasher<AppUser> _passwordHasher;
        private readonly ILogger<AuthenticationRepository> _logger;

        public AuthenticationRepository(
            ApplicationDBContext context,
            IPasswordHasher<AppUser> passwordHasher,
            ILogger<AuthenticationRepository> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<AppUser?> GetLoginByUser(LoginDtos loginDto)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.UserName.ToLower() == loginDto.Username.ToLower());

                if (user == null)
                {
                    _logger.LogWarning("Login attempt with invalid username");
                    return null;
                }

                var storedPassword = await _context.Passwords
                    .FirstOrDefaultAsync(x => x.BSN == user.BSN);

                if (storedPassword == null)
                {
                    _logger.LogWarning($"No password found for user {user.BSN}");
                    return null;
                }

                var result = _passwordHasher.VerifyHashedPassword(
                    user,
                    storedPassword.PasswordHash,
                    loginDto.Password
                );

                if (result == PasswordVerificationResult.Failed)
                {
                    _logger.LogWarning($"Invalid password attempt for user {user.UserName}");
                    return null;
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login verification");
                throw;
            }
        }

        public async Task<UserType?> GetUserRoleBySessionId(string sessionId)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.SessionEnd > DateTime.Now);

            if (session == null)
            {
                return null;
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.BSN == session.BSN);

            return user?.UserType;
        }
    }
}