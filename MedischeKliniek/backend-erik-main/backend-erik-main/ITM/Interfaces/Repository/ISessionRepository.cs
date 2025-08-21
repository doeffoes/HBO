using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.Session;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface ISessionRepository
    {
        Task<Session?> GetActiveSessionForUser(int bsn);
        Task<string> CreateSession(AppUser user, int durationInMinutes);
        Task CleanupExpiredSessions(int bsn);
        Task<Session?> GetSessionById(string sessionId);
        Task UpdateSession(Session session);
    }
}