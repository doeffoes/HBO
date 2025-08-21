using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using ITM.Interfaces;
using Lionsgate_setup.src.model.Session;
using Lionsgate_setup.src.model.User;

namespace ITM.Repository
{
    public class SessionRepository : ISessionRepository
    {
        private readonly ApplicationDBContext? _context;

        public async Task<Session?> GetActiveSessionForUser(int bsn)
        {
            return await _context!.Sessions
                .FirstOrDefaultAsync(s => s.BSN == bsn && s.SessionEnd > DateTime.UtcNow);
        }

        public async Task<string> CreateSession(AppUser user, int durationInMinutes)
        {
            var session = new Session
            {
                User = user,
                BSN = user.BSN,
                SessionId = Guid.NewGuid().ToString(),
                SessionEnd = DateTime.UtcNow.AddMinutes(durationInMinutes),
                UserName = user.UserName
            };

            await _context!.Sessions.AddAsync(session);
            await _context.SaveChangesAsync();
            return session.SessionId;
        }

        public async Task CleanupExpiredSessions(int bsn)
        {
            var expired = await _context!.Sessions
                .Where(s => s.BSN == bsn && s.SessionEnd <= DateTime.UtcNow)
                .ToListAsync();

            if (expired.Any())
            {
                _context.Sessions.RemoveRange(expired);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Session?> GetSessionById(string sessionId)
        {
            return await _context!.Sessions
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
        }

        public async Task UpdateSession(Session session)
        {
            _context!.Sessions.Update(session);
            await _context.SaveChangesAsync();
        }
    }
}