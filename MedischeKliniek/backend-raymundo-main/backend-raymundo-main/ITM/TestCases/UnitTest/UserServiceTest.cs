using Moq;
using Service.Account;
using Service.Interfaces;
using DTOs.Login;
using DataAccess.Entities.User;
using DataAccess.Entities.Passwords;
using DataAccess.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Service;

namespace UnitTest
{
    public class UserServiceTest
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IPasswordHasherService> _mockPasswordHasherService;
        private readonly Mock<IPasswordRepository> _mockPasswordRepository;
        private readonly Mock<ILogger<UserService>> _mockLogger;
        private readonly UserService _userService;

        public UserServiceTest()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockPasswordHasherService = new Mock<IPasswordHasherService>();
            _mockPasswordRepository = new Mock<IPasswordRepository>();
            _mockLogger = new Mock<ILogger<UserService>>();
            _userService = new UserService(
                _mockUserRepository.Object,
                _mockPasswordHasherService.Object,
                _mockPasswordRepository.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task LoginUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var loginDto = new LoginDTO { Username = "testuser", Password = "securePassword123" };
            var user = new User
            {
                UserName = "testuser",
                BSN = 123456789,
                FirstName = "Test",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "Test Policy"
            };
            var passwordEntity = new Passwords
            {
                PasswordHash = "hashedPassword",
                Salt = "randomSalt",
                BSN = user.BSN,
                User = user
            };

            _mockUserRepository.Setup(repo => repo.GetUserByUsername(loginDto.Username.ToLower()))
                .ReturnsAsync(user);
            _mockPasswordRepository.Setup(repo => repo.GetPasswordByBsn(user.BSN))
                .ReturnsAsync(passwordEntity);
            _mockPasswordHasherService.Setup(service => service.HashPasswordWithSalt(loginDto.Password, passwordEntity.Salt))
                .Returns(passwordEntity.PasswordHash);

            // Act
            var result = await _userService.LoginUser(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.UserName, result.UserName);
        }

        [Fact]
        public async Task LoginUser_InvalidUsername_ReturnsNull()
        {
            // Arrange
            var loginDto = new LoginDTO { Username = "invaliduser", Password = "password" };
            _mockUserRepository.Setup(repo => repo.GetUserByUsername(loginDto.Username.ToLower()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _userService.LoginUser(loginDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginUser_PasswordMismatch_ReturnsNull()
        {
            // Arrange
            var loginDto = new LoginDTO { Username = "testuser", Password = "wrongPassword" };
            var user = new User
            {
                UserName = "testuser",
                BSN = 123456789,
                FirstName = "Test",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "Test Policy"
            };
            var passwordEntity = new Passwords
            {
                PasswordHash = "hashedPassword",
                Salt = "randomSalt",
                BSN = user.BSN,
                User = user
            };

            _mockUserRepository.Setup(repo => repo.GetUserByUsername(loginDto.Username.ToLower()))
                .ReturnsAsync(user);
            _mockPasswordRepository.Setup(repo => repo.GetPasswordByBsn(user.BSN))
                .ReturnsAsync(passwordEntity);
            _mockPasswordHasherService.Setup(service => service.HashPasswordWithSalt(loginDto.Password, passwordEntity.Salt))
                .Returns("incorrectHash");

            // Act
            var result = await _userService.LoginUser(loginDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task RegisterUser_ValidUserAndPassword_CreatesUserAndPassword()
        {
            // Arrange
            var user = new User
            {
                UserName = "newuser",
                BSN = 987654321,
                FirstName = "New",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "New Street",
                AddressNumber = "456",
                City = "New City",
                PostalCode = "67890",
                CountryOfResidence = "New Country",
                InsurancePolicy = "New Policy"
            };
            var password = "securePassword123";

            _mockUserRepository.Setup(repo => repo.UserExists(user.UserName))
                .ReturnsAsync(false);
            _mockUserRepository.Setup(repo => repo.CreateUser(user))
                .ReturnsAsync(true);
            _mockPasswordHasherService.Setup(service => service.HashPassword(password))
                .Returns(("hashedPassword", "randomSalt"));
            _mockPasswordRepository.Setup(repo => repo.CreatePassword(It.IsAny<Passwords>()))
                .ReturnsAsync(true);

            // Act
            var result = await _userService.RegisterUser(user, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.UserName, result.UserName);
        }

        [Fact]
        public async Task RegisterUser_UserAlreadyExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var user = new User
            {
                UserName = "existinguser",
                BSN = 987654321,
                FirstName = "Existing",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "Existing Street",
                AddressNumber = "789",
                City = "Existing City",
                PostalCode = "54321",
                CountryOfResidence = "Existing Country",
                InsurancePolicy = "Existing Policy"
            };
            var password = "securePassword123";

            _mockUserRepository.Setup(repo => repo.UserExists(user.UserName))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.RegisterUser(user, password));
        }

        [Fact]
        public async Task RegisterUser_FailedToCreateUser_ThrowsInvalidOperationException()
        {
            // Arrange
            var user = new User
            {
                UserName = "newuser",
                BSN = 987654321,
                FirstName = "New",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "New Street",
                AddressNumber = "456",
                City = "New City",
                PostalCode = "67890",
                CountryOfResidence = "New Country",
                InsurancePolicy = "New Policy"
            };
            var password = "securePassword123";

            _mockUserRepository.Setup(repo => repo.UserExists(user.UserName))
                .ReturnsAsync(false);
            _mockUserRepository.Setup(repo => repo.CreateUser(user))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.RegisterUser(user, password));
        }

        [Fact]
        public async Task RegisterUser_FailedToCreatePassword_ThrowsInvalidOperationException()
        {
            // Arrange
            var user = new User
            {
                UserName = "newuser",
                BSN = 987654321,
                FirstName = "New",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "default.png",
                PhoneNumber = 1234567890,
                StreetName = "New Street",
                AddressNumber = "456",
                City = "New City",
                PostalCode = "67890",
                CountryOfResidence = "New Country",
                InsurancePolicy = "New Policy"
            };
            var password = "securePassword123";

            _mockUserRepository.Setup(repo => repo.UserExists(user.UserName))
                .ReturnsAsync(false);
            _mockUserRepository.Setup(repo => repo.CreateUser(user))
                .ReturnsAsync(true);
            _mockPasswordHasherService.Setup(service => service.HashPassword(password))
                .Returns(("hashedPassword", "randomSalt"));
            _mockPasswordRepository.Setup(repo => repo.CreatePassword(It.IsAny<Passwords>()))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.RegisterUser(user, password));
        }
    }
}
