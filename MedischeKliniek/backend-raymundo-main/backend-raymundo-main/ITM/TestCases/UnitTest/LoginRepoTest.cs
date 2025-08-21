using System.Security.Cryptography;
using DataAccess.DbConnection;
using DataAccess.Entities.Passwords;
using DataAccess.Entities.Session;
using DataAccess.Entities.User;
using DTOs.Login;
using DataAccess.Repositories.LoginRepo;
using Microsoft.EntityFrameworkCore;

namespace UnitTest
{
    public class LoginRepositoryTest
    {
        private async Task<AppDbContext> CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unieke database voor elke test
                .Options;

            var context = new AppDbContext(options);

            // Seed data
            var user = new User
            {
                BSN = 12345,
                UserName = "testuser",
                FirstName = "Test",
                LastName = "User",
                UserType = "Patient",
                ProfilePicture = "ProfilePic",
                PhoneNumber = 1234567890,
                StreetName = "Street",
                AddressNumber = "1",
                City = "City",
                PostalCode = "12345",
                CountryOfResidence = "Country",
                InsurancePolicy = "Policy",
                Province = "Province"
            };

            var passwordSalt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            var passwordHash = new LoginRepository(context).RefactorPasswordToHash("password", passwordSalt).Hash;

            var passwordEntity = new Passwords
            {
                BSN = user.BSN,
                PasswordHash = passwordHash,
                Salt = passwordSalt,
                User = user
            };

            await context.Users!.AddAsync(user);
            await context.Passwords!.AddAsync(passwordEntity);
            await context.SaveChangesAsync();

            return context;
        }


        [Fact]
        public async Task GetLoginByUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);
            var loginDto = new LoginDTO { Username = "testuser", Password = "password" };

            // Act
            var result = await repository.GetLoginByUser(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("testuser", result!.UserName);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetLoginByUser_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);
            var loginDto = new LoginDTO { Username = "wronguser", Password = "password" };

            // Act
            var result = await repository.GetLoginByUser(loginDto);

            // Assert
            Assert.Null(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task RegisterUser_ValidUser_ReturnsUser()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);
            var newUser = new User
            {
                BSN = 67890,
                UserName = "newuser",
                FirstName = "New",
                LastName = "User",
                UserType = "Patient",
                ProfilePicture = "ProfilePic",
                PhoneNumber = 1234567890,
                StreetName = "Street",
                AddressNumber = "1",
                City = "City",
                PostalCode = "12345",
                CountryOfResidence = "Country",
                InsurancePolicy = "Policy",
                Province = "Province"
            };

            // Act
            var result = await repository.RegisterUser(newUser, "newpassword");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("newuser", result!.UserName);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task CreateSessionAsync_ValidUser_ReturnsSessionId()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);
            var user = await context.Users!.FirstAsync();

            // Act
            var sessionId = await repository.CreateSessionAsync(user);

            // Assert
            Assert.NotNull(sessionId);
            Assert.NotEmpty(sessionId);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task CreateSessionAsync_ExpiredSessions_RemovesAndCreatesNewSession()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);
            var user = await context.Users!.FirstAsync();

            context.Sessions!.Add(new Session
            {
                BSN = user.BSN,
                SessionEnd = DateTime.Now.AddMinutes(-10), // Expired session
                SessionId = Guid.NewGuid().ToString(),
                UserName = user.UserName,
                User = user
            });
            await context.SaveChangesAsync();

            // Act
            var sessionId = await repository.CreateSessionAsync(user);
            var activeSessions = context.Sessions!.Count(s => s.BSN == user.BSN);

            // Assert
            Assert.NotNull(sessionId);
            Assert.NotEmpty(sessionId);
            Assert.Equal(1, activeSessions); // Only the new session should exist

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetUserRoleBySessionId_ValidSessionId_ReturnsUserRole()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);
            var user = await context.Users!.FirstAsync();
            var sessionId = await repository.CreateSessionAsync(user);

            // Act
            var userRole = await repository.GetUserRoleBySessionId(sessionId);

            // Assert
            Assert.NotNull(userRole);
            Assert.Equal("Patient", userRole);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetUserRoleBySessionId_InvalidSessionId_ReturnsNull()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new LoginRepository(context);

            // Act
            var userRole = await repository.GetUserRoleBySessionId("invalidsessionid");

            // Assert
            Assert.Null(userRole);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }
    }
}
