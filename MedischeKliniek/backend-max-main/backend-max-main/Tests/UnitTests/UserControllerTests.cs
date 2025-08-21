using System;
using System.Threading.Tasks;
using api.Controllers;
using api.Dtos;
using api.Interfaces;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace api.Tests.Controller
{
    public class UserControllerTest
    {
        private readonly Mock<ILoginRepository> _mockLoginRepository;
        private readonly Mock<IAccountService> _mockAccountService;
        private readonly AccountController _accountController;

        public UserControllerTest()
        {
            _mockLoginRepository = new Mock<ILoginRepository>();
            _mockAccountService = new Mock<IAccountService>();

            _accountController = new AccountController(_mockAccountService.Object, _mockLoginRepository.Object);
        }

        [Fact]
        public async Task Login_ReturnsOkResult_WhenCredentialsAreValid()
        {
            // Arrange
            var loginDto = new LoginDtos
            {
                Username = "johndoe",
                Password = "TestPassword123!"
            };

            var user = new AppUser
            {
                BSN = 123456789,
                FirstName = "John",
                LastName = "Doe",
                UserName = "johndoe",
                ProfilePicture = "profile.jpg",
                CreateTime = DateTime.UtcNow,
                PhoneNumber = 12123131,
                StreetName = "Main St",
                AddressNumber = "123",
                City = "Anytown",
                PostalCode = "12345",
                CountryOfResidence = "USA",
                InsurancePolicy = "Policy123"
            };

            var validToken = "validToken";

            // Mocking service and repository methods
            _mockAccountService.Setup(service => service.LoginUser(loginDto)).ReturnsAsync(user);
            _mockAccountService.Setup(service => service.CreateSession(user)).ReturnsAsync(validToken);
            _mockAccountService.Setup(service => service.SignInUserAsync(It.IsAny<HttpContext>(), user)).Returns(Task.CompletedTask);

            // Mock HttpContext to ensure it's not null
            var httpContext = new DefaultHttpContext();
            _accountController.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            // Act
            var result = await _accountController.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedData = Assert.IsType<NewUserDtos>(okResult.Value);
            Assert.Equal(user.UserName, returnedData.UserName);
            Assert.Equal(validToken, returnedData.Token);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
        {
            // Arrange
            var loginDto = new LoginDtos
            {
                Username = "unknownuser",
                Password = "WrongPassword"
            };

            // Mocking service to return null for invalid login
            _mockAccountService.Setup(service => service.LoginUser(loginDto)).ReturnsAsync((AppUser)null);

            // Act
            var result = await _accountController.Login(loginDto);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Invalid username or password", unauthorizedResult.Value);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenSessionCreationFails()
        {
            // Arrange
            var loginDto = new LoginDtos
            {
                Username = "johndoe",
                Password = "TestPassword123!"
            };

            var user = new AppUser
            {
                BSN = 123456789,
                FirstName = "John",
                LastName = "Doe",
                UserName = "johndoe",
                ProfilePicture = "profile.jpg",
                CreateTime = DateTime.UtcNow,
                PhoneNumber = 12123131,
                StreetName = "Main St",
                AddressNumber = "123",
                City = "Anytown",
                PostalCode = "12345",
                CountryOfResidence = "USA",
                InsurancePolicy = "Policy123"
            };

            // Mocking service methods
            _mockAccountService.Setup(service => service.LoginUser(loginDto)).ReturnsAsync(user);
            _mockAccountService.Setup(service => service.CreateSession(user)).ReturnsAsync((string)null); // Simulate failure in session creation

            // Act
            var result = await _accountController.Login(loginDto);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Something went wrong while creating the session", unauthorizedResult.Value);
        }
    }
}
