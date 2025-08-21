using Lionsgate_setup.src.model.User;
using ITM.Tests.TestBase;
using ITM.Controllers;
using System.Threading.Tasks;
using ITM.Tests.Helpers;
using System;
using ITM.Dtos;
using ITM.Dtos.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ITM.Interfaces;
using Xunit;
using api.Dtos.Account;
using Moq;

namespace ITM.Tests.UnitTests.Controllers
{
    [Trait("Category", "Unit")]
    public class AccountControllerTests : DatabaseTestBase
    {
        private readonly Mock<IAuthenticationService> _authServiceMock;
        private readonly Mock<ISessionService> _sessionServiceMock;
        private readonly Mock<IUserRegistrationService> _registrationServiceMock;
        private readonly AccountController _controller;

        public AccountControllerTests()
        {
            _authServiceMock = new Mock<IAuthenticationService>();
            _sessionServiceMock = new Mock<ISessionService>();
            _registrationServiceMock = new Mock<IUserRegistrationService>();

            _controller = new AccountController(
                _authServiceMock.Object,
                _sessionServiceMock.Object,
                _registrationServiceMock.Object);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOk()
        {
            // Arrange
            var loginDto = new LoginDtos { Username = "testuser", Password = "Test123!" };
            var user = TestDataHelper.CreateTestUser();
            var token = "test-token";
            var expectedResponse = new LoginResponse
            {
                Message = "Login successful",
                User = new NewUserDtos { UserName = user.UserName }
            };

            _authServiceMock.Setup(x => x.ValidateLoginRequest(loginDto))
                .ReturnsAsync((true, null));
            _authServiceMock.Setup(x => x.AuthenticateUser(loginDto))
                .ReturnsAsync((user, token, null));
            _authServiceMock.Setup(x => x.CreateLoginResponse(user))
                .Returns(expectedResponse);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.Equal("Login successful", response.Message);
            Assert.Equal(loginDto.Username, response.User.UserName);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDtos { Username = "testuser", Password = "wrong" };

            _authServiceMock.Setup(x => x.ValidateLoginRequest(loginDto))
                .ReturnsAsync((true, null));
            _authServiceMock.Setup(x => x.AuthenticateUser(loginDto))
                .ReturnsAsync((null, null, "INVALID_CREDENTIALS"));

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            dynamic response = unauthorizedResult.Value;
            Assert.Equal("Username or password is incorrect", response.Message);
        }

        [Fact]
        public async Task Register_ValidData_ReturnsOk()
        {
            // Arrange
            var registerDto = TestDataHelper.CreateTestRegisterDto();
            var user = TestDataHelper.CreateTestUser();

            _registrationServiceMock.Setup(x => x.ValidateRegistration(registerDto))
                .ReturnsAsync((true, Array.Empty<string>()));
            _registrationServiceMock.Setup(x => x.RegisterUser(It.IsAny<AppUser>(), registerDto.Password))
                .ReturnsAsync(user);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var userDto = Assert.IsType<NewUserDtos>(okResult.Value);
            Assert.Equal(registerDto.UserName, userDto.UserName);
        }

        [Fact]
        public async Task CheckSession_ValidSession_ReturnsTrue()
        {
            // Arrange
            var sessionId = "test-session";
            var httpContext = new DefaultHttpContext();

            // Use CookieCollection instead of RequestCookieCollection
            httpContext.Request.Headers.Add("Cookie", $"SessionId={sessionId}");

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            _sessionServiceMock.Setup(x => x.ValidateAndGetSession(sessionId))
                .ReturnsAsync((true, UserType.Patient));

            // Act
            var result = _controller.CheckSession();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.True((bool)okResult.Value);
        }
    }
}