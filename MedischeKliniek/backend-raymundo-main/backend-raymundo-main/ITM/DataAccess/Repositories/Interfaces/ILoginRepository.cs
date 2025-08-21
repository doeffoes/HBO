
using DataAccess.Entities.User;
using DTOs.Login;
namespace DataAccess.Repositories.Interfaces;

public interface ILoginRepository
{
    Task<User?> GetLoginByUser(LoginDTO loginDto);
    Task<User?> RegisterUser(User appUser, string password);
    Task<string> CreateSessionAsync(User user);
    Task<string?> GetUserRoleBySessionId(string sessionId);
}
