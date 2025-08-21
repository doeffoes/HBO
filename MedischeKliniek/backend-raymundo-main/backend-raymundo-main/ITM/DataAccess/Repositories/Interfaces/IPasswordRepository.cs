using DataAccess.Entities.Passwords;

namespace DataAccess.Repositories.Interfaces
{
    public interface IPasswordRepository
    {
        Task<Passwords?> GetPasswordByBsn(int bsn);
        Task<bool> CreatePassword(Passwords password);
    }
}