using Xunit;
using Moq;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ITM.Controllers;
using ITM.Interfaces;
using ITM.Dtos;
using api.Dtos.Account;
using Lionsgate_setup.src.model.User;
using Microsoft.Extensions.Primitives;

namespace ITM.Tests.UnitTests.Controllers
{
    [Trait("Category", "Unit")]
    public class AccountControllerTests
    {
        private readonly Mock<IAccountService> _accountServiceMock;
        private readonly Mock<HttpContext> _httpContextMock;
        private readonly AccountController _controller;

        public AccountControllerTests()
        {
            _accountServiceMock = new Mock<IAccountService>();
            _httpContextMock = new Mock<HttpContext>();
            _controller = new AccountController(_accountServiceMock.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = _httpContextMock.Object
                }
            };
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOk()
        {
            // Arrange
            var loginDto = new LoginDtos { Username = "test", Password = "pass" };
            var user = CreateTestUser();
            var token = "test-token";

            _accountServiceMock.Setup(x => x.GetLoginByUser(loginDto))
                .ReturnsAsync(user);
            _accountServiceMock.Setup(x => x.CreateSessionAsync(user))
                .ReturnsAsync(token);

            var responseCookies = new Mock<IResponseCookies>();
            _httpContextMock.Setup(x => x.Response.Cookies)
                .Returns(responseCookies.Object);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Get the actual response type
            var response = Assert.IsAssignableFrom<object>(okResult.Value);
            var props = response.GetType().GetProperties();

            // Verify response has expected properties
            var userProp = props.FirstOrDefault(p => p.Name == "user");
            Assert.NotNull(userProp);
            var userValue = userProp.GetValue(response) as NewUserDtos;
            Assert.NotNull(userValue);
            Assert.Equal(user.UserName, userValue.UserName);

            // Verify cookie was set
            responseCookies.Verify(x => x.Append(
                "SessionId",
                token,
                It.Is<CookieOptions>(o =>
                    o.HttpOnly &&
                    o.Secure &&
                    o.SameSite == SameSiteMode.Strict)
            ));
        }

        [Fact]
        public async Task Register_ValidData_ReturnsOk()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                UserName = "test",
                Password = "pass",
                FirstName = "Test",
                LastName = "User",
                PhoneNumber = 612345678,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "POL123"
            };
            var user = CreateTestUser();

            _accountServiceMock.Setup(x => x.RegisterUser(It.IsAny<AppUser>(), registerDto.Password))
                .ReturnsAsync(user);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var userDto = Assert.IsType<NewUserDtos>(okResult.Value);
            Assert.Equal(user.UserName, userDto.UserName);
        }

        [Fact]
        public async Task CheckSession_ValidSession_ReturnsTrue()
        {
            // Arrange
            var sessionId = "test-session";
            var cookieCollection = new Mock<IRequestCookieCollection>();
            cookieCollection.Setup(x => x.TryGetValue("SessionId", out sessionId))
                .Returns(true);

            _httpContextMock.Setup(x => x.Request.Cookies)
                .Returns(cookieCollection.Object);
            _accountServiceMock.Setup(x => x.GetUserRoleBySessionId(sessionId))
                .ReturnsAsync(UserType.Patient);

            // Act
            var result = await _controller.CheckSession();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.True((bool)okResult.Value);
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