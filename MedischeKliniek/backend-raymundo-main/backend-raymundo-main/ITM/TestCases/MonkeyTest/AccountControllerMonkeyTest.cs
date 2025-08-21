using System.Text;
using DTOs.Register;
using Newtonsoft.Json;

namespace MonkeyTest
{
    public class AccountControllerMonkeyTest : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AccountControllerMonkeyTest(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task MonkeyTest_Register()
        {
            var random = new Random();
            for (int i = 0; i < 100; i++)
            {
                var registerDto = new RegisterDTO
                {
                    UserName = GenerateRandomString(random, 10),
                    Password = GenerateRandomString(random, 10),
                    FirstName = GenerateRandomString(random, 10),
                    LastName = GenerateRandomString(random, 10),
                    PhoneNumber = random.Next(1000000000, 1999999999),
                    StreetName = GenerateRandomString(random, 10),
                    AddressNumber = random.Next(1, 1000).ToString(),
                    City = GenerateRandomString(random, 10),
                    PostalCode = GenerateRandomString(random, 6),
                    CountryOfResidence = GenerateRandomString(random, 10),
                    InsurancePolicy = GenerateRandomString(random, 10),
                    Province = GenerateRandomString(random, 10)
                };

                var content = new StringContent(JsonConvert.SerializeObject(registerDto), Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("/api/account/register", content);

                // Assert that the response status code is not 500 (Internal Server Error)
                Assert.NotEqual(System.Net.HttpStatusCode.InternalServerError, response.StatusCode);
            }
        }

        private string GenerateRandomString(Random random, int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[length];
            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }
            return new string(stringChars);
        }
    }
}