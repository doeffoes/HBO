using DataAccess.DbConnection;
using DataAccess.Entities.Session;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;

namespace DataAccess.Repositories.SessionRepository
{
    public class SessionRepository(AppDbContext context) : ISessionRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<Session?> GetSessionByBSN(int bsn)
        {
            return await _context.Sessions!.FirstOrDefaultAsync(s => s.BSN == bsn && s.SessionEnd > DateTime.UtcNow);
        }

        public async Task<Session?> GetSessionBySessionId(string sessionId)
        {
            return await _context.Sessions!.FirstOrDefaultAsync(s => s.SessionId == sessionId && s.SessionEnd > DateTime.UtcNow);
        }

        public async Task<bool> CreateSession(Session session)
        {
            await _context.Sessions!.AddAsync(session);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoveExpiredSessions(int bsn)
        {
            var expiredSessions = _context.Sessions!.Where(s => s.BSN == bsn && s.SessionEnd <= DateTime.UtcNow);
            _context.Sessions!.RemoveRange(expiredSessions);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}