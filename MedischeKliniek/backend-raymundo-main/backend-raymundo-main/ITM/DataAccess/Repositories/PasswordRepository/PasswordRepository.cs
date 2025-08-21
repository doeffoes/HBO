using DataAccess.DbConnection;
using DataAccess.Entities.Passwords;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;

namespace DataAccess.Repositories.PasswordRepository
{
    public class PasswordRepository(AppDbContext context) : IPasswordRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<Passwords?> GetPasswordByBsn(int bsn)
        {
            return await _context.Passwords!.FirstOrDefaultAsync(p => p.BSN == bsn);
        }

        public async Task<bool> CreatePassword(Passwords password)
        {
            await _context.Passwords!.AddAsync(password);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}