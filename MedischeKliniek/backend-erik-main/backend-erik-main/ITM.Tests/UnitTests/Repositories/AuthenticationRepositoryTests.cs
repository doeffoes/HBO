using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using api.Dtos.Account;
using Lionsgate_setup.src.model.User;
using System;
using System.Threading.Tasks;
using ITM.Tests.TestBase;
using Microsoft.AspNetCore.Identity;
using ITM.Repository;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Lionsgate_setup.src.model.Session;

namespace ITM.Tests.UnitTests.Repository
{
    [Trait("Category", "Unit")]
    public class AuthenticationRepositoryTests : DatabaseTestBase
    {
        private readonly Mock<IPasswordHasher<AppUser>> _passwordHasherMock;
        private readonly Mock<ILogger<AuthenticationRepository>> _loggerMock;
        private readonly AuthenticationRepository _repository;

        public AuthenticationRepositoryTests()
        {
            _passwordHasherMock = new Mock<IPasswordHasher<AppUser>>();
            _loggerMock = new Mock<ILogger<AuthenticationRepository>>();

            _repository = new AuthenticationRepository(
                Context,
                _passwordHasherMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetLoginByUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var (user, password) = await SeedTestUserWithPassword();
            var loginDto = new LoginDtos
            {
                Username = user.UserName,
                Password = "password123"
            };

            _passwordHasherMock
                .Setup(x => x.VerifyHashedPassword(user, password.PasswordHash, loginDto.Password))
                .Returns(PasswordVerificationResult.Success);

            // Act
            var result = await _repository.GetLoginByUser(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.BSN, result.BSN);
            Assert.Equal(user.UserName, result.UserName);
        }

        [Fact]
        public async Task GetLoginByUser_InvalidUsername_ReturnsNull()
        {
            // Arrange
            var loginDto = new LoginDtos
            {
                Username = "nonexistent",
                Password = "password123"
            };

            // Act
            var result = await _repository.GetLoginByUser(loginDto);

            // Assert
            Assert.Null(result);
            VerifyLogWarning("invalid username");
        }

        [Fact]
        public async Task GetUserRoleBySessionId_ValidSession_ReturnsUserType()
        {
            // Arrange
            var user = await SeedTestUser(userType: UserType.Patient);
            var session = new Session
            {
                SessionId = Guid.NewGuid().ToString(),
                BSN = user.BSN,
                User = user,
                UserName = user.UserName,
                SessionEnd = DateTime.Now.AddMinutes(30)
            };

            await Context.Sessions.AddAsync(session);
            await Context.SaveChangesAsync();

            // Act
            var userType = await _repository.GetUserRoleBySessionId(session.SessionId);

            // Assert
            Assert.NotNull(userType);
            Assert.Equal(UserType.Patient, userType);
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