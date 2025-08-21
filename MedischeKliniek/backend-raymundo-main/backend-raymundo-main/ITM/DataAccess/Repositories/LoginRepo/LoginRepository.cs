
using System.Security.Cryptography;
using System.Text;
using DataAccess.DbConnection;
using DataAccess.Entities.Passwords;
using DataAccess.Entities.Session;
using DataAccess.Entities.User;
using DTOs.Login;
using DataAccess.Repositories.Interfaces;
using Konscious.Security.Cryptography;
using Microsoft.EntityFrameworkCore;


namespace DataAccess.Repositories.LoginRepo;


public class LoginRepository(AppDbContext context) : ILoginRepository
{
    private readonly AppDbContext _context = context;

    public async Task<User?> GetLoginByUser(LoginDTO loginDto)
    {
        var user = _context.Users!.FirstOrDefault(x => x.UserName == loginDto.Username.ToLower());

        if (user == null)
            return null;

        var passwordEntity = await _context.Passwords!.FirstOrDefaultAsync(x => x.BSN == user.BSN);

        if (passwordEntity == null)
            return null;

        var hashPassword = RefactorPasswordToHash(loginDto.Password, passwordEntity.Salt);

        if (passwordEntity.PasswordHash != hashPassword.Hash)
        {
            return null;
        }

        return user;
    }

    public async Task<User?> RegisterUser(User appUser, string password)
    {
        // Add the user to the database
        _context.Users!.Add(appUser);
        await _context.SaveChangesAsync();

        var (Hash, Salt) = RefactorPasswordToHash(password);

        var passwordModel = new Passwords
        {
            PasswordHash = Hash,
            Salt = Salt,
            BSN = appUser.BSN,
            User = appUser
        };

        await _context.Passwords!.AddAsync(passwordModel);
        await _context.SaveChangesAsync();

        if (appUser == null || password == null)
            return null;

        return appUser;
    }

    public (string Hash, string Salt) RefactorPasswordToHash(string password, string? salt = null)
    {
        if (salt == null)
        {
            byte[] saltBytes = new byte[16];
            RandomNumberGenerator.Fill(saltBytes);
            salt = Convert.ToBase64String(saltBytes);
        }

        var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = Convert.FromBase64String(salt),
            DegreeOfParallelism = 8,
            MemorySize = 65536,
            Iterations = 4
        };

        byte[] hash = argon2.GetBytes(16);

        return (Convert.ToBase64String(hash), salt);
    }

    public async Task<string> CreateSessionAsync(User user)
    {
        var existingSession = await _context.Sessions!
        .FirstOrDefaultAsync(s => s.BSN == user.BSN && s.SessionEnd > DateTime.Now);

        if (existingSession != null)
        {
            return existingSession.SessionId!;
        }

        // Remove expired sessions
        var expiredSessions = _context.Sessions!
        .Where(s => s.BSN == user.BSN && s.SessionEnd <= DateTime.Now);
        _context.Sessions!.RemoveRange(expiredSessions);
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

    public async Task<string?> GetUserRoleBySessionId(string sessionId)
    {
        var session = await _context.Sessions!
        .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.SessionEnd > DateTime.Now);

        if (session == null)
        {
            return null;
        }

        var user = await _context.Users!
        .FirstOrDefaultAsync(u => u.BSN == session.BSN);

        return user?.UserType;
    }
}
