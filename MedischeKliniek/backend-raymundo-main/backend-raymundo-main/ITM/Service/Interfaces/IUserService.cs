using DataAccess.Entities.User;
using DTOs.Login;

namespace Service.Interfaces
{
    public interface IUserService
    {
        Task<User?> LoginUser(LoginDTO loginDto);
        Task<User?> RegisterUser(User user, string password);
    }
}