using DataAccess.Entities.Passwords;

namespace Service.Interfaces
{
    public interface IPasswordHasherService
    {
        (string Hash, string Salt) HashPassword(string password);
        string HashPasswordWithSalt(string password, string salt);
        Task<Passwords?> GetPasswordByBsn(int bsn);
        Task<bool> CreatePassword(Passwords password);
    }
}