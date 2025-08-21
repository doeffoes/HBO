using System.Net.Http.Json;
using DTOs.NewUser;
using DTOs.Register;
using Microsoft.AspNetCore.Mvc.Testing;


namespace IntegrationTest
{
    public class AccountControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AccountControllerIntegrationTest(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_ValidModel_ReturnsOkResult()
        {
            // Arrange
            var registerDTO = new RegisterDTO
            {
                UserName = "testeruser",
                Password = "Password123!",
                BSN = 123456782,
                FirstName = "Tester",
                LastName = "User",
                ProfilePicture = "profile.jpg",
                PhoneNumber = 1234567890,
                StreetName = "Main St",
                AddressNumber = "123",
                City = "Amsterdam",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "Policy123",
                UserType = "Patient",
                Province = "Noord-Holland"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/account/register", registerDTO);

            // Assert
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Response status code does not indicate success: {response.StatusCode} ({response.ReasonPhrase}). Content: {errorContent}");
            }

            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<NewUserDTO>();
            Assert.NotNull(result);
            Assert.Equal(registerDTO.UserName, result!.UserName);
        }
    }
}