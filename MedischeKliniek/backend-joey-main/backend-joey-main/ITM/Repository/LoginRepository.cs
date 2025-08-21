using api.Data;
using api.Dtos.Account;
using ITM.Interfaces;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.Passwords;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.Session;

namespace ITM.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly IPasswordHasher<AppUser> _passwordHasher;
        private readonly ILogger<LoginRepository> _logger;

        public LoginRepository(
            ApplicationDBContext context,
            IPasswordHasher<AppUser> passwordHasher,
            ILogger<LoginRepository> logger)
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

                await CreateSessionAsync(user);

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login verification");
                throw;
            }
        }

        public async Task<AppUser?> RegisterUser(AppUser appUser, string password)
        {
            // Check if user already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.UserName.ToLower() == appUser.UserName.ToLower());

            if (existingUser != null)
            {
                _logger.LogWarning($"Username {appUser.UserName} already exists");
                return null!;
            }

            // Use the BSN provided by the user
            if (appUser.BSN == 0)
            {
                _logger.LogWarning("BSN must be provided by the user");
                return null!;
            }

            // First add and save the user
            await _context.Users.AddAsync(appUser);
            await _context.SaveChangesAsync();

            // Create password with the BSN
            var hashedPassword = _passwordHasher.HashPassword(appUser, password);
            var passwordModel = new Passwords
            {
                PasswordHash = hashedPassword,
                BSN = appUser.BSN,
                User = appUser
            };

            await _context.Passwords.AddAsync(passwordModel);
            await _context.SaveChangesAsync();

            return appUser;
        }

        public async Task<string> CreateSessionAsync(AppUser user)
        {
            var existingSession = await _context.Sessions
                .FirstOrDefaultAsync(s => s.BSN == user.BSN && s.SessionEnd > DateTime.Now);

            if (existingSession != null)
            {
                return existingSession.SessionId!;
            }

            // Remove expired sessions
            var expiredSessions = _context.Sessions
                .Where(s => s.BSN == user.BSN && s.SessionEnd <= DateTime.Now);
            _context.Sessions.RemoveRange(expiredSessions);
            await _context.SaveChangesAsync();

            var session = new Session
            {
                User = user,
                BSN = user.BSN,
                SessionId = Guid.NewGuid().ToString(),
                SessionEnd = DateTime.Now.AddMinutes(30),
                UserName = user.UserName
            };
            await _context.Sessions.AddAsync(session);
            await _context.SaveChangesAsync();

            return session.SessionId;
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