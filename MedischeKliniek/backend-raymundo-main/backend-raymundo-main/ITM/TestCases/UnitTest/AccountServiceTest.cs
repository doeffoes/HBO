using System.Security.Claims;
using DataAccess.Entities.User;
using DTOs.Login;
using DTOs.Register;
using Microsoft.AspNetCore.Http;
using Moq;
using Service.Account;
using Service.Interfaces;

namespace UnitTest
{
    public class AccountServiceTest
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<ISessionService> _mockSessionService;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly AccountService _accountService;

        public AccountServiceTest()
        {
            _mockUserService = new Mock<IUserService>();
            _mockSessionService = new Mock<ISessionService>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _accountService = new AccountService(_mockUserService.Object, _mockSessionService.Object, _mockHttpContextAccessor.Object);
        }

        [Fact]
        public async Task RegisterUser_ValidModel_ReturnsUser()
        {
            // Arrange
            var registerDTO = new RegisterDTO
            {
                UserName = "testuser",
                Password = "Password123!"
            };

            var user = new User
            {
                UserName = "testuser",
                FirstName = "TestFirstName",
                LastName = "TestLastName",
                UserType = "TestUserType",
                ProfilePicture = "TestProfilePicture",
                PhoneNumber = 1234567890,
                StreetName = "TestStreet",
                AddressNumber = "123",
                City = "TestCity",
                PostalCode = "12345",
                CountryOfResidence = "TestCountry",
                InsurancePolicy = "TestInsurancePolicy"
            };

            _mockUserService.Setup(service => service.RegisterUser(It.IsAny<User>(), It.IsAny<string>()))
                            .ReturnsAsync(user);

            // Act
            var result = await _accountService.RegisterUser(registerDTO);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(registerDTO.UserName, result!.UserName);
        }

        [Fact]
        public async Task RegisterUser_InvalidModel_ReturnsNull()
        {
            // Arrange
            var registerDTO = new RegisterDTO
            {
                UserName = "",
                Password = "Password123!"
            };

            // Act
            var result = await _accountService.RegisterUser(registerDTO);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetLoggedInUser_ValidUser_ReturnsUser()
        {
            // Arrange
            var userName = "testuser";
            var user = new User
            {
                UserName = userName,
                FirstName = "TestFirstName",
                LastName = "TestLastName",
                UserType = "TestUserType",
                ProfilePicture = "TestProfilePicture",
                PhoneNumber = 1234567890,
                StreetName = "TestStreet",
                AddressNumber = "123",
                City = "TestCity",
                PostalCode = "12345",
                CountryOfResidence = "TestCountry",
                InsurancePolicy = "TestInsurancePolicy"
            };

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userName)
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            };

            _mockHttpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(httpContext);
            _mockUserService.Setup(service => service.LoginUser(It.IsAny<LoginDTO>())).ReturnsAsync(user);

            // Act
            var result = await _accountService.GetLoggedInUser();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userName, result!.UserName);
        }

        [Fact]
        public async Task GetLoggedInUser_NoUser_ReturnsNull()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            _mockHttpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(httpContext);

            // Act
            var result = await _accountService.GetLoggedInUser();

            // Assert
            Assert.Null(result);
        }
    }
}