using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface IUserRepository
    {
        Task<AppUser?> RegisterUser(AppUser appUser, string password);
        Task<AppUser?> GetUserByUsername(string username);
        Task<bool> UserExists(string username);
    }
}