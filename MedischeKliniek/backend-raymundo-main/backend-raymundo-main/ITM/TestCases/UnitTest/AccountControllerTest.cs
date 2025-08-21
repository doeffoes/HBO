using API.Controllers.Account;
using DTOs.Login;
using DTOs.Register;
using DTOs.NewUser;
using DTOs.Token;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service.Interfaces;
using Microsoft.AspNetCore.Http.Features;
using DTOs.User;

namespace UnitTest
{
    public class AccountControllerTest
    {
        private readonly Mock<IAccountService> _mockService;
        private readonly AccountController _controller;

        public AccountControllerTest()
        {
            _mockService = new Mock<IAccountService>();
            _controller = new AccountController(_mockService.Object);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            _controller.ControllerContext.HttpContext.Features.Set<ISessionFeature>(new SessionFeatureStub());
            _controller.ControllerContext.HttpContext.Session = new Mock<ISession>().Object;
        }

        [Fact]
        public async Task Register_ValidModel_ReturnsOkResult()
        {
            // Arrange
            var registerDTO = new RegisterDTO
            {
                UserName = "testuser",
                Password = "Password123!"
            };

            var newUser = new NewUserDTO
            {
                UserName = "testuser"
            };

            _mockService.Setup(service => service.RegisterUser(registerDTO))
                        .ReturnsAsync(newUser);

            // Act
            var result = await _controller.Register(registerDTO);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<NewUserDTO>(okResult.Value);
            Assert.Equal(registerDTO.UserName, returnValue.UserName);
        }

        [Fact]
        public async Task Register_InvalidModel_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("UserName", "Required");

            // Act
            var result = await _controller.Register(new RegisterDTO());

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkResult()
        {
            // Arrange
            var loginDTO = new LoginDTO
            {
                Username = "testuser",
                Password = "Password123!"
            };

            var tokenResponse = new TokenResponse
            {
                Token = "testtoken"
            };

            _mockService.Setup(service => service.LoginUser(loginDTO))
                        .ReturnsAsync(tokenResponse);

            // Act
            var result = await _controller.Login(loginDTO);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<TokenResponse>(okResult.Value);
            Assert.Equal(tokenResponse.Token, returnValue.Token);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginDTO = new LoginDTO
            {
                Username = "testuser",
                Password = "WrongPassword"
            };

            _mockService.Setup(service => service.LoginUser(loginDTO))
                        .ReturnsAsync((TokenResponse?)null);

            // Act
            var result = await _controller.Login(loginDTO);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public void Logout_ReturnsOkResult()
        {
            // Act
            var result = _controller.Logout();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetLoggedInUser_ValidUser_ReturnsOkResult()
        {
            // Arrange
            var userDTO = new UserDTO
            {
                UserName = "testuser"
            };

            _mockService.Setup(service => service.GetLoggedInUser())
                        .ReturnsAsync(userDTO);

            // Act
            var result = await _controller.GetLoggedInUser();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<UserDTO>(okResult.Value);
            Assert.Equal(userDTO.UserName, returnValue.UserName);
        }

        [Fact]
        public async Task GetLoggedInUser_InvalidUser_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(service => service.GetLoggedInUser())
                        .ReturnsAsync((UserDTO?)null);

            // Act
            var result = await _controller.GetLoggedInUser();

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CheckSession_ValidSession_ReturnsOkResult()
        {
            // Arrange
            var sessionId = "validSessionId";
            var cookies = new Mock<IRequestCookieCollection>();
            cookies.Setup(c => c["SessionId"]).Returns(sessionId);
            _controller.ControllerContext.HttpContext.Request.Cookies = cookies.Object;

            _mockService.Setup(service => service.GetUserRoleBySessionId(sessionId))
                        .ReturnsAsync("User");

            // Act
            var result = await _controller.CheckSession();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<bool>(okResult.Value);
            Assert.True(returnValue);
        }

        [Fact]
        public async Task CheckSession_InvalidSession_ReturnsOkResult()
        {
            // Arrange
            var sessionId = "invalidSessionId";
            var cookies = new Mock<IRequestCookieCollection>();
            cookies.Setup(c => c["SessionId"]).Returns(sessionId);
            _controller.ControllerContext.HttpContext.Request.Cookies = cookies.Object;

            _mockService.Setup(service => service.GetUserRoleBySessionId(sessionId))
                        .ReturnsAsync((string?)null);

            // Act
            var result = await _controller.CheckSession();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<bool>(okResult.Value);
            Assert.False(returnValue);
        }
    }
}