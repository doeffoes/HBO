using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using ITM.Dtos;
using Lionsgate_setup.src.model.User;

namespace ITM.Interfaces
{
    public interface IUserRegistrationService
    {
        Task<(bool isValid, IEnumerable<string> errors)> ValidateRegistration(RegisterDto registerDto);
        Task<AppUser?> RegisterUser(AppUser appUser, string password);
    }
}