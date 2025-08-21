using Xunit;
using Moq;
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using ITM.Service;
using ITM.Interfaces;
using api.Dtos.Account;
using Lionsgate_setup.src.model.User;

namespace ITM.Tests.UnitTests.Services
{
    [Trait("Category", "Unit")]
    public class AccountServiceTests
    {
        private readonly Mock<ILoginRepository> _loginRepositoryMock;
        private readonly AccountService _service;
        private readonly Mock<HttpContext> _httpContextMock;

        public AccountServiceTests()
        {
            _loginRepositoryMock = new Mock<ILoginRepository>();
            _service = new AccountService(_loginRepositoryMock.Object);
            _httpContextMock = new Mock<HttpContext>();
        }

        [Fact]
        public async Task GetLoginByUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var loginDto = new LoginDtos { Username = "test", Password = "pass" };
            var expectedUser = CreateTestUser();
            _loginRepositoryMock.Setup(x => x.GetLoginByUser(loginDto))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _service.GetLoginByUser(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedUser.UserName, result.UserName);
        }

        [Fact]
        public async Task RegisterUser_ValidData_ReturnsUser()
        {
            // Arrange
            var user = CreateTestUser();
            var password = "password123";
            _loginRepositoryMock.Setup(x => x.RegisterUser(user, password))
                .ReturnsAsync(user);

            // Act
            var result = await _service.RegisterUser(user, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.UserName, result.UserName);
        }

        [Fact]
        public async Task CreateSessionAsync_ValidUser_ReturnsSessionId()
        {
            // Arrange
            var user = CreateTestUser();
            var expectedSessionId = "test-session-id";
            _loginRepositoryMock.Setup(x => x.CreateSessionAsync(user))
                .ReturnsAsync(expectedSessionId);

            // Act - Create a session for the user
            var result = await _service.CreateSessionAsync(user);

            // Assert - Ensure the session id is returned
            Assert.Equal(expectedSessionId, result);
        }

        [Fact]
        public async Task GetUserRoleBySessionId_ValidSession_ReturnsUserType()
        {
            // Arrange
            var sessionId = "test-session-id";
            var expectedUserType = UserType.Patient;
            _loginRepositoryMock.Setup(x => x.GetUserRoleBySessionId(sessionId))
                .ReturnsAsync(expectedUserType);

            // Act
            var result = await _service.GetUserRoleBySessionId(sessionId);

            // Assert
            Assert.Equal(expectedUserType, result);
        }

        private AppUser CreateTestUser()
        {
            return new AppUser
            {
                UserName = "test",
                BSN = 12345,
                FirstName = "Test",
                LastName = "User",
                DateOfBirth = DateTime.Now,
                ProfilePicture = "default.jpg",
                PhoneNumber = 612345678,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "POL123",
                Province = Province.Utrecht,
                UserType = UserType.Patient
            };
        }
    }
}