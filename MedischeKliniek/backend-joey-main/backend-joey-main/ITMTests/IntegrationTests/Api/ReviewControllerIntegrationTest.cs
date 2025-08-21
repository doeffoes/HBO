using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using api.Data;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.Passwords;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using Lionsgate_setup.src.model.Review;
using Lionsgate_setup.src.model.Session;
using Microsoft.AspNetCore.Mvc;

namespace ITMTests.IntegrationTests.Api
{
    [Trait("Category", "Integration")]
    public class ReviewControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly IServiceScope _scope;
        private readonly ApplicationDBContext _context;

        public ReviewControllerIntegrationTest(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
            _scope = factory.Services.CreateScope();
            _context = _scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
        }

        private void SeedDatabaseUser()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var existingUser1 = _context.Users.FirstOrDefault(u => u.BSN == 100000001);
                if (existingUser1 == null)
                {
                    var user = new AppUser
                    {
                        UserName = "likmereet",
                        BSN = 100000001,
                        FirstName = "Test12",
                        LastName = "User12",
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
                        MaritalStatus = "Single",
                        UserType = UserType.Patient
                    };

                    var password = new Passwords
                    {
                        BSN = user.BSN,
                        PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, "Test1231!"),
                        User = user
                    };

                    _context.Users.Add(user);
                    _context.Passwords.Add(password);
                    _context.Sessions.Add(new Session
                    {
                        SessionId = "validsession",
                        BSN = user.BSN,
                        User = user,
                        SessionEnd = DateTime.Now.AddHours(1),
                        UserName = user.UserName
                    });

                }

                var existingUser2 = _context.Users.FirstOrDefault(u => u.BSN == 100000002);
                if (existingUser2 == null)
                {
                    var user2 = new AppUser
                    {
                        UserName = "likmereet2",
                        BSN = 100000002,
                        FirstName = "Test122",
                        LastName = "User122",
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
                        MaritalStatus = "Single",
                        UserType = UserType.MedicalProfessional
                    };

                    var review = new Review
                    {
                        ReviewId = 2,
                        FirstName = "Joey",
                        LastName = "vd",
                        Rating = 2,
                        PatientBSN = 100000001,
                        MedicalProfessionalBSN = 100000002,
                        Message = "hallo",
                        DateOfReview = DateTime.Now
                    };

                    _context.Reviews.Add(review);

                    _context.Users.Add(user2);
                }

                _context.SaveChanges();
            }
        }

        [Fact]
        public async Task CreateReview_ValidForm_returnsOk()
        {
            SeedDatabaseUser();
            var returnModel = true;

            var reviewModel = new Review
            {
                ReviewId = 1,
                FirstName = "Joey",
                LastName = "vd",
                Rating = 2,
                PatientBSN = 100000001,
                MedicalProfessionalBSN = 100000002,
                Message = "hallo",
                DateOfReview = DateTime.Now
            };

            // Act - Send POST request to create a review
            _client.DefaultRequestHeaders.Add("Cookie", "SessionId=validsession");

            var reviewResponse = await _client.PostAsJsonAsync("api/review/create", reviewModel);
            reviewResponse.EnsureSuccessStatusCode();

            var jsonBool = await reviewResponse.Content.ReadAsStringAsync();
            var responseBool = bool.Parse(jsonBool);

            // Assert - Ensure the response matches the expected value
            Assert.Equal(returnModel, responseBool);
        }

        [Fact]
        public async Task CreateReview_ValidForm_returnsBadRequest()
        {
            SeedDatabaseUser();

            var reviewModel = new Review
            {
                ReviewId = 1,
                FirstName = "Joey",
                LastName = "vd",
                Rating = 2,
                PatientBSN = 100000001,
                MedicalProfessionalBSN = 100000002,
                Message = null, // This should trigger the invalid model state
                DateOfReview = DateTime.Now
            };

            _client.DefaultRequestHeaders.Add("Cookie", "SessionId=validsession");

            var reviewResponse = await _client.PostAsJsonAsync("api/review/create", reviewModel);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, reviewResponse.StatusCode);

            var responseContent = await reviewResponse.Content.ReadAsStringAsync();
            var errorResponse = JsonConvert.DeserializeObject<ValidationProblemDetails>(responseContent);

            Assert.NotNull(errorResponse);
            Assert.Contains("Message", errorResponse.Errors.Keys);
            Assert.Contains("The Message field is required.", errorResponse.Errors["Message"]);
        }

        [Fact]
        public async Task GetAllReviews_ValidBsn_ReturnOk()
        {
            // Arrange
            SeedDatabaseUser();
            var bsn = 100000002;

            // Act
            _client.DefaultRequestHeaders.Add("Cookie", "SessionId=validsession");
            var reviewResponse = await _client.GetAsync($"api/review/all/{bsn}");
            reviewResponse.EnsureSuccessStatusCode(); // Ensure we got an OK response

            var jsonString = await reviewResponse.Content.ReadAsStringAsync();
            var reviews = JsonConvert.DeserializeObject<List<Review>>(jsonString);

            // Assert
            Assert.NotNull(reviews);
            Assert.NotEmpty(reviews);
        }

        [Fact]
        public async Task GetAllReviews_InvalidBsn_ReturnBadRequest()
        {
            // Arrange
            SeedDatabaseUser();
            var bsn = -1; // Invalid BSN

            // Act
            _client.DefaultRequestHeaders.Add("Cookie", "SessionId=validsession");
            var reviewResponse = await _client.GetAsync($"api/review/all/{bsn}");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, reviewResponse.StatusCode); // Expect HTTP 400
        }


        [Fact]
        public async Task GetAllReviews_DatabaseIssue_ReturnsInternalServerError()
        {
            // Arrange
            SeedDatabaseUser();
            var bsn = 100000001; // Valid BSN

            // Act
            _client.DefaultRequestHeaders.Add("Cookie", "SessionId=validsession");
            var reviewResponse = await _client.GetAsync($"api/review/all/{bsn}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, reviewResponse.StatusCode);
            var responseString = await reviewResponse.Content.ReadAsStringAsync();
            Assert.Equal(string.Empty, responseString);
        }


        [Fact]
        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
            _scope.Dispose();
        }
    }
}