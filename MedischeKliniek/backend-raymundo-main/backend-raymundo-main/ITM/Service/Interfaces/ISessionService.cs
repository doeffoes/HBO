using DataAccess.Entities.User;
using Microsoft.AspNetCore.Http;

namespace Service.Interfaces
{
    public interface ISessionService
    {
        Task<string?> CreateSession(User user);
        string GenerateSessionId();
        Task<string?> GetUserRoleBySessionId(string sessionId);
        Task SignInUser(HttpContext httpContext, User user);
    }
}