using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using api.Data;
using api.Dtos.Account;
using ITM.Controllers;
using ITM.Interfaces;
using ITM.Service;
using ITM.Repository;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.Passwords;
using Microsoft.AspNetCore.Identity;
using Xunit;
using ITM.Dtos;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Newtonsoft.Json;

namespace ITMTests.IntegrationTests.Api
{
    [Trait("Category", "Integration")]
    public class AccountControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        private readonly WebApplicationFactory<Program> _application;
        private readonly HttpClient _client;
        private readonly IServiceScope _scope;
        private readonly ApplicationDBContext _context;

        public AccountControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            // Create a test server and configure the services for testing
            _application = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    // Remove the existing ApplicationDBContext registration
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDBContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    // Add the in-memory database context
                    services.AddDbContext<ApplicationDBContext>(options =>
                        options.UseInMemoryDatabase($"TestDb ")
                               .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

                    // Register the neccesarry services for testing
                    services.AddScoped<ILoginRepository, LoginRepository>();
                    services.AddScoped<IAccountService, AccountService>();
                    services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
                });
            });

            // Create a scope for the services and get the ApplicationDBContext and HttpClient
            _scope = _application.Services.CreateScope();
            _context = _scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
            _client = _application.CreateClient();
        }

        [Fact]
        public async Task Register_ValidUser_ReturnsOk()
        {
            NewUserDtos? returnModel = null;

            // Arrange - Create a registerDto with valid user data
            var registerDto = new RegisterDto
            {
                BSN = 223456789,
                FirstName = "Test",
                LastName = "User",
                UserName = "testuser",
                ProfilePicture = "default.jpg",
                PhoneNumber = 612345678,
                StreetName = "Test Street",
                AddressNumber = "123",
                Password = "Test123!",
                City = "Test City",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "POL123",
                UserType = 0
            };

            // Act - Register the user
            var registerResponse = await _client.PostAsJsonAsync("/api/account/register", registerDto);
            registerResponse.EnsureSuccessStatusCode();

            var jsonString = await registerResponse.Content.ReadAsStringAsync();

            // Deserialize the response content to NewUserDtos
            var deserializedModel = JsonConvert.DeserializeObject<NewUserDtos>(jsonString);

            if (deserializedModel != null)
            {
                returnModel = deserializedModel;
            }

            // Assert - Ensure the deserialize model is not null
            Assert.NotNull(returnModel);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithToken()
        {
            // Arrange - Create a registerDto with valid user data
            var registerDto = new RegisterDto
            {
                BSN = 123456789,
                FirstName = "Test",
                LastName = "User",
                UserName = "testuser",
                ProfilePicture = "default.jpg",
                PhoneNumber = 612345678,
                StreetName = "Test Street",
                AddressNumber = "123",
                Password = "Test123!",
                City = "Test City",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "POL123",
                UserType = UserType.Patient
            };

            // Create a loginDto with the same credentials
            var loginDto = new LoginDtos
            {
                Username = registerDto.UserName,
                Password = registerDto.Password
            };

            // Act - Register the user first
            var registerResponse = await _client.PostAsJsonAsync("/api/account/register", registerDto);
            registerResponse.EnsureSuccessStatusCode();

            // Act - Login the user with the same credentials
            var loginResponse = await _client.PostAsJsonAsync("/api/account/login", loginDto);
            loginResponse.EnsureSuccessStatusCode();

            var jsonStringLogin = await loginResponse.Content.ReadAsStringAsync();

            // Deserialize the response content to NewUserDtos
            var deserializedModel = JsonConvert.DeserializeObject<NewUserDtos>(jsonStringLogin);

            // Assert - Ensure the deserialized model is not null
            Assert.NotNull(deserializedModel);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange - Create a login with invalid credentials
            var loginDto = new LoginDtos
            {
                Username = "wronguser",
                Password = "wrongpass"
            };

            // Act - Attempt to login with an invalid model
            var response = await _client.PostAsJsonAsync("/api/account/login", loginDto);

            // Assert - Ensure the response status is BadRequest
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_InvalidModel_ReturnsBadRequest()
        {
            // Arrange - Create a LoginDtos with an invalid model
            var loginDto = new LoginDtos
            {
                Username = "",
                Password = ""
            };

            // Act - Attempt to login with an invalid model
            var response = await _client.PostAsJsonAsync("/api/account/login", loginDto);

            // Assert - Ensure the response status is BadRequest
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // Dispose method to clean up the in-memory database and other resources after each test
        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
            _scope.Dispose();
        }
    }
}