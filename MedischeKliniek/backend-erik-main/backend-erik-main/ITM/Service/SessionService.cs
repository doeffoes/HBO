using ITM.Interfaces;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.Session;
using api.Data;
using Microsoft.EntityFrameworkCore;

namespace ITM.Service
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ILogger<SessionService> _logger;
        private const int SESSION_DURATION_MINUTES = 30;

        public SessionService(
            ISessionRepository sessionRepository,
            ILogger<SessionService> logger)
        {
            _sessionRepository = sessionRepository;
            _logger = logger;
        }

        public async Task<string> CreateSessionAsync(AppUser user)
        {
            try
            {
                var existingSession = await _sessionRepository.GetActiveSessionForUser(user.BSN);
                if (existingSession != null)
                {
                    await ExtendSession(existingSession.SessionId!);
                    return existingSession.SessionId!;
                }

                await _sessionRepository.CleanupExpiredSessions(user.BSN);
                return await _sessionRepository.CreateSession(user, SESSION_DURATION_MINUTES);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating session for user {user.UserName}");
                throw;
            }
        }

        public async Task<Session?> GetSessionById(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
            {
                _logger.LogWarning("Attempted to get session with null or empty sessionId");
                return null;
            }

            return await _sessionRepository.GetSessionById(sessionId);
        }

        public async Task<(bool isValid, UserType? userType)> ValidateSession(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
            {
                return (false, null);
            }

            var session = await _sessionRepository.GetSessionById(sessionId);
            if (session == null || session.SessionEnd <= DateTime.UtcNow)
            {
                return (false, null);
            }

            return (true, session.User?.UserType);
        }

        public async Task ExtendSession(string sessionId)
        {
            try
            {
                var session = await _sessionRepository.GetSessionById(sessionId);
                if (session != null)
                {
                    session.SessionEnd = DateTime.UtcNow.AddMinutes(SESSION_DURATION_MINUTES);
                    await _sessionRepository.UpdateSession(session);
                    _logger.LogInformation($"Extended session {sessionId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to extend session {sessionId}");
                throw;
            }
        }

        public async Task<(bool isValid, UserType? userType)> ValidateAndGetSession(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
            {
                return (false, null);
            }

            var session = await _sessionRepository.GetSessionById(sessionId);
            if (session == null || session.SessionEnd <= DateTime.UtcNow)
            {
                return (false, null);
            }

            return (true, session.User?.UserType);
        }

        public async Task CleanupExpiredSessions(int bsn)
        {
            await _sessionRepository.CleanupExpiredSessions(bsn);
        }
    }
}