using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Lionsgate_setup.src.model.User;
using ITM.Tests.Helpers;
using ITM.Tests.TestBase;
using Microsoft.AspNetCore.Identity;
using ITM.Repository;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;

namespace ITM.Tests.UnitTests.Repository
{
    [Trait("Category", "Unit")]
    public class UserRepositoryTests : DatabaseTestBase
    {
        private readonly Mock<IPasswordHasher<AppUser>> _passwordHasherMock;
        private readonly Mock<ILogger<UserRepository>> _loggerMock;
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            _passwordHasherMock = new Mock<IPasswordHasher<AppUser>>();
            _loggerMock = new Mock<ILogger<UserRepository>>();

            _repository = new UserRepository(
                Context,
                _passwordHasherMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task RegisterUser_ValidData_ReturnsUser()
        {
            // Arrange
            var user = TestDataHelper.CreateTestUser();
            var password = "password123";
            var hashedPassword = "hashedPassword";

            _passwordHasherMock
                .Setup(x => x.HashPassword(It.IsAny<AppUser>(), password))
                .Returns(hashedPassword);

            // Act
            var result = await _repository.RegisterUser(user, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.BSN, result.BSN);
            Assert.Equal(user.UserName, result.UserName);

            var savedPassword = await Context.Passwords.FirstOrDefaultAsync(p => p.BSN == user.BSN);
            Assert.NotNull(savedPassword);
            Assert.Equal(hashedPassword, savedPassword.PasswordHash);
        }

        [Fact]
        public async Task RegisterUser_DuplicateUsername_ReturnsNull()
        {
            // Arrange
            var existingUser = await SeedTestUser(
                bsn: 123456789,
                username: "testuser"
            );

            var newUser = TestDataHelper.CreateTestUser(
                bsn: 987654321,  // Different BSN
                username: "testuser" // Same username
            );

            // Act
            var result = await _repository.RegisterUser(newUser, "password123");

            // Assert
            Assert.Null(result);
            VerifyLogWarning("already exists");
        }

        [Fact]
        public async Task RegisterUser_InvalidBSN_ReturnsNull()
        {
            // Arrange
            var user = TestDataHelper.CreateTestUser(bsn: 0);

            // Act
            var result = await _repository.RegisterUser(user, "password123");

            // Assert
            Assert.Null(result);
            VerifyLogWarning("BSN must be provided");
        }

        [Fact]
        public async Task GetUserByUsername_ExistingUser_ReturnsUser()
        {
            // Arrange
            var seededUser = await SeedTestUser();

            // Act
            var result = await _repository.GetUserByUsername(seededUser.UserName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(seededUser.BSN, result.BSN);
            Assert.Equal(seededUser.UserName, result.UserName);
        }

        [Fact]
        public async Task UserExists_ExistingUsername_ReturnsTrue()
        {
            // Arrange
            await SeedTestUser();

            // Act
            var result = await _repository.UserExists("testuser");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UserExists_NonExistentUsername_ReturnsFalse()
        {
            // Act
            var result = await _repository.UserExists("nonexistent");

            // Assert
            Assert.False(result);
        }

        private void VerifyLogWarning(string messageContains)
        {
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((o, t) => o.ToString().Contains(messageContains)),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()
                ),
                Times.Once
            );
        }
    }
}