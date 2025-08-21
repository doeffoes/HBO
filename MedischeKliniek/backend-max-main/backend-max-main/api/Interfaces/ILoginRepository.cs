using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using Lionsgate_setup.src.model.User;

namespace api.Interfaces
{
    public interface ILoginRepository
    {
        Task<AppUser?> GetLoginByUser(LoginDtos loginDto);
        Task<AppUser?> RegisterUser(AppUser appUser, string password);
        Task<string> CreateSessionAsync(AppUser user);
        Task<UserType?> GetUserRoleBySessionId(string sessionId);
    }
}
