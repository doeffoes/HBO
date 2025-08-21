using api.Data;
using api.Dtos;
using api.Interfaces;
using Lionsgate_setup.src.model.User;
using Konscious.Security.Cryptography;
using System.Text;
using Lionsgate_setup.src.model.Passwords;
using Microsoft.EntityFrameworkCore;
using Lionsgate_setup.src.model.Session;

namespace api.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly ApplicationDBContext _context;
        public LoginRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<AppUser?> GetLoginByUser(LoginDtos loginDto)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserName == loginDto.Username.ToLower());

            var hashPassword = await RefactorPasswordToHash(loginDto.Password);

            var password = _context.Passwords.FirstOrDefault(x => x.PasswordHash == hashPassword.ToString());

            if (user.BSN != password.BSN)
                return null;

            return user;
        }

        public async Task<AppUser?> RegisterUser(AppUser appUser, string password)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [user] ON");
                    _context.Users.Add(appUser);
                    await _context.SaveChangesAsync();
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [user] OFF");
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            var hashPassword = await RefactorPasswordToHash(password);

            var passwordModel = new Passwords
            {
                PasswordHash = hashPassword,
                BSN = appUser.BSN,
                User = appUser
            };

            await _context.Passwords.AddAsync(passwordModel);
            await _context.SaveChangesAsync();

            if (appUser == null || password == null)
                return null;

            return appUser;
        }

        private async Task<string> RefactorPasswordToHash(string verifyPassword)
        {
            var password = verifyPassword;
            var salt = Encoding.UTF8.GetBytes("E-rik"); // Generate a new salt for each user

            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 8,
                MemorySize = 65536,
                Iterations = 4
            };

            byte[] hash = argon2.GetBytes(16);

            return Convert.ToBase64String(hash);
        }

        public async Task<string> CreateSessionAsync(AppUser user)
        {
            var existingSession = await _context.Sessions
            .FirstOrDefaultAsync(s => s.BSN == user.BSN && s.SessionEnd > DateTime.Now);

            if (existingSession != null)
            {
                return existingSession.SessionId;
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
