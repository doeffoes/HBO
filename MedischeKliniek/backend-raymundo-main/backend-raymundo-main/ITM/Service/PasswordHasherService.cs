using System.Text;
using Konscious.Security.Cryptography;
using Service.Interfaces;
using DataAccess.Repositories.Interfaces;
using DataAccess.Entities.Passwords;
using System.Security.Cryptography;

namespace Service
{
    public class PasswordHasherService(IPasswordRepository passwordRepository) : IPasswordHasherService
    {
        private readonly IPasswordRepository _passwordRepository = passwordRepository;

        public (string Hash, string Salt) HashPassword(string password)
        {
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 8,
                MemorySize = 65536,
                Iterations = 4
            };

            byte[] hash = argon2.GetBytes(16);

            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public string HashPasswordWithSalt(string password, string salt)
        {
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = Convert.FromBase64String(salt),
                DegreeOfParallelism = 8,
                MemorySize = 65536,
                Iterations = 4
            };

            byte[] hash = argon2.GetBytes(16);

            return Convert.ToBase64String(hash);
        }

        public async Task<Passwords?> GetPasswordByBsn(int bsn)
        {
            return await _passwordRepository.GetPasswordByBsn(bsn);
        }

        public async Task<bool> CreatePassword(Passwords password)
        {
            return await _passwordRepository.CreatePassword(password);
        }
    }
}