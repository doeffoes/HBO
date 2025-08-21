using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using ITM.Dtos;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface ILoginRepository
    {
        Task<AppUser?> GetLoginByUser(LoginDtos loginDto);
        Task<AppUser?> RegisterUser(AppUser appUser, string password);
        Task<string> CreateSessionAsync(AppUser user);
        Task<UserType?> GetUserRoleBySessionId(string sessionId);
    }
}