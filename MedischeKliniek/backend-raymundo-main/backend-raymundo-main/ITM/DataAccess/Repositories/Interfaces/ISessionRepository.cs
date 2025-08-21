using DataAccess.Entities.Session;

namespace DataAccess.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<Session?> GetSessionByBSN(int bsn);
        Task<Session?> GetSessionBySessionId(string sessionId);
        Task<bool> CreateSession(Session session);
        Task<bool> RemoveExpiredSessions(int bsn);
    }
}