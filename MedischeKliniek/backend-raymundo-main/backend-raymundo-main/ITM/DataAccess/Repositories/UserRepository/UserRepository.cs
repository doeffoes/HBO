using DataAccess.DbConnection;
using DataAccess.Entities.User;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;

namespace DataAccess.Repositories.UserRepository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<User?> GetUserByBSN(int bsn)
        {
            return await _context.Users!.FirstOrDefaultAsync(u => u.BSN == bsn);
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            return await _context.Users!.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<bool> CreateUser(User user)
        {
            await _context.Users!.AddAsync(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UserExists(string username)
        {
            return await _context.Users!.AnyAsync(u => u.UserName == username);
        }
    }
}