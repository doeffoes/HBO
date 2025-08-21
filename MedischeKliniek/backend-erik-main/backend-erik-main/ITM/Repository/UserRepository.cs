using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using ITM.Interfaces;
using Lionsgate_setup.src.model.Passwords;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Identity;

namespace ITM.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly IPasswordHasher<AppUser> _passwordHasher;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(
            ApplicationDBContext context,
            IPasswordHasher<AppUser> passwordHasher,
            ILogger<UserRepository> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<AppUser?> RegisterUser(AppUser appUser, string password)
        {
            if (await UserExists(appUser.UserName))
            {
                _logger.LogWarning($"Username {appUser.UserName} already exists");
                return null;
            }

            if (appUser.BSN == 0)
            {
                _logger.LogWarning("BSN must be provided by the user");
                return null;
            }

            await _context.Users.AddAsync(appUser);
            await _context.SaveChangesAsync();

            var hashedPassword = _passwordHasher.HashPassword(appUser, password);
            var passwordModel = new Passwords
            {
                PasswordHash = hashedPassword,
                BSN = appUser.BSN,
                User = appUser
            };

            await _context.Passwords.AddAsync(passwordModel);
            await _context.SaveChangesAsync();

            return appUser;
        }

        public async Task<AppUser?> GetUserByUsername(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.UserName.ToLower() == username.ToLower());
        }

        public async Task<bool> UserExists(string username)
        {
            return await _context.Users
                .AnyAsync(x => x.UserName.ToLower() == username.ToLower());
        }
    }
}