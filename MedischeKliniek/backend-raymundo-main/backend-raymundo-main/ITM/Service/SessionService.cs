using System.Security.Claims;
using DataAccess.Entities.User;
using DataAccess.Entities.Session;
using DataAccess.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Service.Interfaces;

namespace Service
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IUserRepository _userRepository;

        public SessionService(ISessionRepository sessionRepository, IUserRepository userRepository)
        {
            _sessionRepository = sessionRepository;
            _userRepository = userRepository;
        }

        public async Task<string?> CreateSession(User user)
        {
            var existingSession = await _sessionRepository.GetSessionByBSN(user.BSN);

            if (existingSession != null)
            {
                return existingSession.SessionId;
            }

            await _sessionRepository.RemoveExpiredSessions(user.BSN);

            var session = new Session
            {
                User = user,
                BSN = user.BSN,
                SessionId = GenerateSessionId(),
                SessionEnd = DateTime.Now.AddMinutes(30),
                UserName = user.UserName
            };

            var created = await _sessionRepository.CreateSession(session);
            return created ? session.SessionId : null;
        }

        public virtual string GenerateSessionId()
        {
            return Guid.NewGuid().ToString();
        }

        public async Task<string?> GetUserRoleBySessionId(string sessionId)
        {
            var session = await _sessionRepository.GetSessionBySessionId(sessionId);

            if (session == null)
            {
                return null;
            }

            var user = await _userRepository.GetUserByBSN(session.BSN);

            return user?.UserType;
        }

        public async Task SignInUser(HttpContext httpContext, User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName),
                new("UserType", user.UserType.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

            var sessionId = await CreateSession(user);

            if (sessionId != null)
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };
                httpContext.Response.Cookies.Append("SessionId", sessionId, cookieOptions);
            }
        }
    }
}
