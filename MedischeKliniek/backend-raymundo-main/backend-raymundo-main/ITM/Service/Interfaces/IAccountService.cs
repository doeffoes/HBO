using System.Net.Http;
using Microsoft.AspNetCore.Http;
using DataAccess.Entities.User;
using DTOs.Login;
using DTOs.User;
using DTOs.Register;
using DTOs.NewUser;
using DTOs.Token;
using Service.Account;

namespace Service.Interfaces;

public interface IAccountService
{
    Task<UserDTO?> GetLoginByUser(LoginDTO loginDto);
    Task<NewUserDTO?> RegisterUser(RegisterDTO registerDTO);
    Task<string?> CreateSession(UserDTO user);
    Task<string?> GetUserRoleBySessionId(string sessionId);
    Task<TokenResponse?> LoginUser(LoginDTO loginDto);
    Task<UserDTO?> GetLoggedInUser();
}
