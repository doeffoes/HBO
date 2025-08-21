using DataAccess.Entities.User;
using DTOs.Login;
using DataAccess.Repositories.Interfaces;
using Service.Interfaces;
using DataAccess.Entities.Passwords;
using Microsoft.Extensions.Logging;


namespace Service
{
    public class UserService(IUserRepository userRepository, IPasswordHasherService passwordHasherService, IPasswordRepository passwordRepository, ILogger<UserService> logger) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IPasswordHasherService _passwordHasherService = passwordHasherService;
        private readonly IPasswordRepository _passwordRepository = passwordRepository;
        private readonly ILogger<UserService> _logger = logger;

        public async Task<User?> LoginUser(LoginDTO loginDto)
        {
            _logger.LogInformation("Attempting to log in user: {Username}", loginDto.Username);
            var user = await _userRepository.GetUserByUsername(loginDto.Username.ToLower());
            if (user == null)
            {
                _logger.LogWarning("User not found: {Username}", loginDto.Username);
                return null;
            }
            var passwordEntity = await _passwordRepository.GetPasswordByBsn(user.BSN);

            if (passwordEntity == null)
            {
                _logger.LogWarning("Password not found for user: {Username}", loginDto.Username);
                return null;
            }
            var hashPassword = _passwordHasherService.HashPasswordWithSalt(loginDto.Password, passwordEntity.Salt);

            if (passwordEntity.PasswordHash != hashPassword)
            {
                _logger.LogWarning("Password mismatch for user: {Username}", loginDto.Username);
                return null;
            }
            _logger.LogInformation("User logged in successfully: {Username}", loginDto.Username);
            return user;
        }

        public async Task<User?> RegisterUser(User user, string password)
        {
            await EnsureUserDoesNotExist(user.UserName);
            await CreateUser(user);
            await CreatePassword(user, password);
            return user;
        }

        private async Task EnsureUserDoesNotExist(string username)
        {
            var userExists = await _userRepository.UserExists(username);
            if (userExists)
            {
                throw new InvalidOperationException("User already exists");
            }
        }

        private async Task CreateUser(User user)
        {
            var createdUser = await _userRepository.CreateUser(user);
            if (!createdUser)
            {
                throw new InvalidOperationException("User creation failed");
            }
        }

        private async Task CreatePassword(User user, string password)
        {
            var (hashPassword, salt) = _passwordHasherService.HashPassword(password);

            var passwordModel = new Passwords
            {
                PasswordHash = hashPassword,
                Salt = salt,
                BSN = user.BSN,
                User = user
            };

            var createdPassword = await _passwordRepository.CreatePassword(passwordModel);
            if (!createdPassword)
            {
                throw new InvalidOperationException("Password creation failed");
            }
        }
    }
}