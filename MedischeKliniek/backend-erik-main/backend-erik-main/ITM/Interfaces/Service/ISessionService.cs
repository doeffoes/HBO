using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using ITM.Dtos;
using Lionsgate_setup.src.model.Session;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface ISessionService
    {
        Task<string> CreateSessionAsync(AppUser user);
        Task<Session?> GetSessionById(string sessionId);
        Task ExtendSession(string sessionId);
        Task<(bool isValid, UserType? userType)> ValidateAndGetSession(string sessionId);
        Task CleanupExpiredSessions(int bsn);
    }
}