using System.Security.Claims;
using DataAccess.Entities.User;
using DataAccess.Entities.Session;
using DataAccess.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Moq;
using Microsoft.Extensions.DependencyInjection;
using Service;

namespace UnitTest
{
    public class SessionServiceTest
    {
        private readonly Mock<ISessionRepository> _mockSessionRepository;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<SessionService> _mockSessionService;

        public SessionServiceTest()
        {
            _mockSessionRepository = new Mock<ISessionRepository>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockSessionService = new Mock<SessionService>(_mockSessionRepository.Object, _mockUserRepository.Object)
            {
                CallBase = true
            };
        }

        [Fact]
        public async Task CreateSession_ValidUser_ReturnsSessionId()
        {
            // Arrange
            var user = new User
            {
                BSN = 123456789,
                UserName = "testuser",
                FirstName = "Test",
                LastName = "User",
                UserType = "User",
                ProfilePicture = "profile.jpg",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "Test Policy"
            };

            var generatedSessionId = "mocked-session-id";
            _mockSessionService.Setup(service => service.GenerateSessionId()).Returns(generatedSessionId);
            _mockSessionRepository.Setup(repo => repo.GetSessionByBSN(user.BSN)).ReturnsAsync((Session?)null);
            _mockSessionRepository.Setup(repo => repo.CreateSession(It.Is<Session>(s => s.SessionId == generatedSessionId)))
                .ReturnsAsync(true);

            // Act
            var result = await _mockSessionService.Object.CreateSession(user);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(generatedSessionId, result);
        }


        [Fact]
        public async Task CreateSession_ExistingSession_ReturnsExistingSessionId()
        {
            // Arrange
            var user = new User
            {
                BSN = 123456789,
                UserName = "testuser",
                FirstName = "Test",
                LastName = "User",
                UserType = "User",
                ProfilePicture = "profile.jpg",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "Test Policy"
            };
            var existingSession = new Session { SessionId = "session123", BSN = user.BSN, User = user, UserName = user.UserName };
            _mockSessionRepository.Setup(repo => repo.GetSessionByBSN(user.BSN)).ReturnsAsync(existingSession);

            // Act
            var result = await _mockSessionService.Object.CreateSession(user);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(existingSession.SessionId, result);
        }

        [Fact]
        public async Task GetUserRoleBySessionId_ValidSessionId_ReturnsUserRole()
        {
            // Arrange
            var sessionId = "session123";
            var session = new Session
            {
                SessionId = sessionId,
                BSN = 123456789,
                User = new User
                {
                    BSN = 123456789,
                    UserName = "testuser",
                    FirstName = "Test",
                    LastName = "User",
                    UserType = "User",
                    ProfilePicture = "profile.jpg",
                    PhoneNumber = 1234567890,
                    StreetName = "Test Street",
                    AddressNumber = "123",
                    City = "Test City",
                    PostalCode = "12345",
                    CountryOfResidence = "Test Country",
                    InsurancePolicy = "Test Policy"
                },
                UserName = "testuser"
            };
            var user = new User
            {
                BSN = 123456789,
                UserName = "testuser",
                FirstName = "Test",
                LastName = "User",
                UserType = "User",
                ProfilePicture = "profile.jpg",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "Test Policy"
            };
            _mockSessionRepository.Setup(repo => repo.GetSessionBySessionId(sessionId)).ReturnsAsync(session);
            _mockUserRepository.Setup(repo => repo.GetUserByBSN(session.BSN)).ReturnsAsync(user);

            // Act
            var result = await _mockSessionService.Object.GetUserRoleBySessionId(sessionId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.UserType, result);
        }

        [Fact]
        public async Task GetUserRoleBySessionId_InvalidSessionId_ReturnsNull()
        {
            // Arrange
            var sessionId = "invalidSessionId";
            _mockSessionRepository.Setup(repo => repo.GetSessionBySessionId(sessionId)).ReturnsAsync((Session?)null);

            // Act
            var result = await _mockSessionService.Object.GetUserRoleBySessionId(sessionId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task SignInUser_ValidUser_CallsSignInAsync()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();

            var mockAuthenticationService = new Mock<IAuthenticationService>();
            httpContext.RequestServices = new ServiceCollection()
                .AddSingleton(mockAuthenticationService.Object)
                .BuildServiceProvider();

            var user = new User
            {
                UserName = "testuser",
                UserType = "User",
                FirstName = "Test",
                LastName = "User",
                ProfilePicture = "profile.jpg",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "Test Policy"
            };

            var claims = new List<Claim>
    {
        new(ClaimTypes.Name, user.UserName),
        new("UserType", user.UserType)
    };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // Act
            await _mockSessionService.Object.SignInUser(httpContext, user);

            // Assert
            mockAuthenticationService.Verify(service =>
                service.SignInAsync(
                    httpContext,
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    It.Is<ClaimsPrincipal>(cp => cp.Identity is ClaimsIdentity && ((ClaimsIdentity)cp.Identity).Name == user.UserName),
                    It.IsAny<AuthenticationProperties>()
                ), Times.Once);
        }
    }
}
