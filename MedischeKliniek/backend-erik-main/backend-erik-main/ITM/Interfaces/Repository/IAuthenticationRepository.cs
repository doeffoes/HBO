using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface IAuthenticationRepository
    {
        Task<AppUser?> GetLoginByUser(LoginDtos loginDto);
        Task<UserType?> GetUserRoleBySessionId(string sessionId);
    }
}