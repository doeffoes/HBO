using DataAccess.Entities.User;

namespace DataAccess.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByBSN(int bsn);
        Task<User?> GetUserByUsername(string username);
        Task<bool> CreateUser(User user);
        Task<bool> UserExists(string username);
    }
}