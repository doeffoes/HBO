using System.Security.Cryptography;
using Moq;
using Service.Account;
using DataAccess.Repositories.Interfaces;
using DataAccess.Entities.Passwords;
using DataAccess.Entities.User;
using Service;

namespace UnitTest
{
    public class PasswordHasherServiceTest
    {
        private readonly Mock<IPasswordRepository> _mockPasswordRepository;
        private readonly PasswordHasherService _passwordHasherService;

        public PasswordHasherServiceTest()
        {
            _mockPasswordRepository = new Mock<IPasswordRepository>();
            _passwordHasherService = new PasswordHasherService(_mockPasswordRepository.Object);
        }

        [Fact]
        public void HashPassword_ValidPassword_ReturnsHashAndSalt()
        {
            // Arrange
            string password = "securePassword123";

            // Act
            var result = _passwordHasherService.HashPassword(password);

            // Assert
            Assert.NotNull(result.Hash);
            Assert.NotNull(result.Salt);
            Assert.NotEmpty(result.Hash);
            Assert.NotEmpty(result.Salt);
        }

        [Fact]
        public void HashPasswordWithSalt_ValidInputs_ReturnsConsistentHash()
        {
            // Arrange
            string password = "securePassword123";
            string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

            // Act
            string hash1 = _passwordHasherService.HashPasswordWithSalt(password, salt);
            string hash2 = _passwordHasherService.HashPasswordWithSalt(password, salt);

            // Assert
            Assert.NotNull(hash1);
            Assert.NotNull(hash2);
            Assert.Equal(hash1, hash2); // Hashes should be identical for the same password and salt
        }

        [Fact]
        public async Task GetPasswordByBsn_ValidBsn_ReturnsPassword()
        {
            // Arrange
            int bsn = 123456789;
            var user = new User
            {
                FirstName = "Test",
                LastName = "User",
                UserName = "testUser",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "TestPolicy"
            }; // Assuming User class has these properties
            var password = new Passwords { BSN = bsn, User = user, PasswordHash = "hashedPassword", Salt = "salt" };
            _mockPasswordRepository.Setup(repo => repo.GetPasswordByBsn(bsn)).ReturnsAsync(password);

            // Act
            var result = await _passwordHasherService.GetPasswordByBsn(bsn);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(password.PasswordHash, result.PasswordHash);
            Assert.Equal(password.Salt, result.Salt);
        }

        [Fact]
        public async Task GetPasswordByBsn_InvalidBsn_ReturnsNull()
        {
            // Arrange
            int bsn = 123456789;
            _mockPasswordRepository.Setup(repo => repo.GetPasswordByBsn(bsn)).ReturnsAsync((Passwords?)null);

            // Act
            var result = await _passwordHasherService.GetPasswordByBsn(bsn);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreatePassword_ValidPassword_ReturnsTrue()
        {
            // Arrange
            var password = new Passwords
            {
                BSN = 123456789,
                User = new User
                {
                    FirstName = "Test",
                    LastName = "User",
                    UserName = "testUser",
                    UserType = "Standard",
                    ProfilePicture = "default.png",
                    PhoneNumber = 1234567890,
                    StreetName = "Test Street",
                    AddressNumber = "123",
                    City = "Test City",
                    PostalCode = "12345",
                    CountryOfResidence = "Test Country",
                    InsurancePolicy = "TestPolicy"
                },
                PasswordHash = "hashedPassword",
                Salt = "salt"
            };
            _mockPasswordRepository.Setup(repo => repo.CreatePassword(password)).ReturnsAsync(true);

            // Act
            var result = await _passwordHasherService.CreatePassword(password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CreatePassword_InvalidPassword_ReturnsFalse()
        {
            // Arrange
            var password = new Passwords
            {
                BSN = 123456789,
                User = new User
                {
                    FirstName = "Test",
                    LastName = "User",
                    UserName = "testUser",
                    UserType = "Standard",
                    ProfilePicture = "default.png",
                    PhoneNumber = 1234567890,
                    StreetName = "Test Street",
                    AddressNumber = "123",
                    City = "Test City",
                    PostalCode = "12345",
                    CountryOfResidence = "Test Country",
                    InsurancePolicy = "TestPolicy"
                },
                PasswordHash = "hashedPassword",
                Salt = "salt"
            };
            _mockPasswordRepository.Setup(repo => repo.CreatePassword(password)).ReturnsAsync(false);

            // Act
            var result = await _passwordHasherService.CreatePassword(password);

            // Assert
            Assert.False(result);
        }
    }
}
