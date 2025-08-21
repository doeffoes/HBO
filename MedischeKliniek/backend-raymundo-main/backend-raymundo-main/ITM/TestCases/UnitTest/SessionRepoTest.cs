using DataAccess.DbConnection;
using DataAccess.Entities.Session;
using DataAccess.Repositories.SessionRepository;
using DataAccess.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace UnitTest
{
    public class SessionRepositoryTest
    {
        private async Task<AppDbContext> CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);

            // Ensure the database is deleted before seeding new data
            await context.Database.EnsureDeletedAsync();

            // Seed data
            var user = new User
            {
                BSN = 12345,
                UserName = "testUserName",
                FirstName = "Test",
                LastName = "User",
                UserType = "Admin",
                ProfilePicture = "profilePicUrl",
                PhoneNumber = 1234567890,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "12345",
                CountryOfResidence = "Test Country",
                InsurancePolicy = "TestPolicy",
                Province = "Test Province"
            };

            var session = new Session
            {
                SessionId = "existingSession",
                BSN = 12345,
                SessionEnd = DateTime.UtcNow.AddHours(1),
                User = user,
                UserName = "testUserName"
            };

            await context.Users!.AddAsync(user);
            await context.Sessions!.AddAsync(session);
            await context.SaveChangesAsync();

            return context;
        }

        [Fact]
        public async Task GetSessionByBSN_ValidBSN_ReturnsSession()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetSessionByBSN(12345);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(12345, result!.BSN);
            Assert.Equal("existingSession", result.SessionId);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetSessionByBSN_InvalidBSN_ReturnsNull()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetSessionByBSN(67890);

            // Assert
            Assert.Null(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetSessionBySessionId_ValidSessionId_ReturnsSession()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetSessionBySessionId("existingSession");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("existingSession", result!.SessionId);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetSessionBySessionId_InvalidSessionId_ReturnsNull()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);

            // Act
            var result = await repository.GetSessionBySessionId("nonExistingSession");

            // Assert
            Assert.Null(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task CreateSession_ValidSession_ReturnsTrue()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);
            var user = new User
            {
                BSN = 67890,
                UserName = "newUserName",
                FirstName = "New",
                LastName = "User",
                UserType = "User",
                ProfilePicture = "newProfilePicUrl",
                PhoneNumber = 987654321,
                StreetName = "New Street",
                AddressNumber = "456",
                City = "New City",
                PostalCode = "67890",
                CountryOfResidence = "New Country",
                InsurancePolicy = "NewPolicy",
                Province = "Test Province"
            };

            await context.Users!.AddAsync(user);
            await context.SaveChangesAsync();

            var newSession = new Session
            {
                SessionId = "newSession",
                BSN = 67890,
                SessionEnd = DateTime.UtcNow.AddHours(2),
                User = user,
                UserName = "newUserName"
            };

            // Act
            var result = await repository.CreateSession(newSession);

            // Assert
            Assert.True(result);

            var createdSession = await context.Sessions!.FirstOrDefaultAsync(s => s.SessionId == "newSession");
            Assert.NotNull(createdSession);
            Assert.Equal(67890, createdSession!.BSN);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task RemoveExpiredSessions_ExpiredSessionExists_ReturnsTrue()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);

            var expiredSession = new Session
            {
                SessionId = "expiredSession",
                BSN = 12345,
                SessionEnd = DateTime.UtcNow.AddHours(-1),
                User = await context.Users!.FirstAsync(),
                UserName = "expiredUserName"
            };
            await context.Sessions!.AddAsync(expiredSession);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.RemoveExpiredSessions(12345);

            // Assert
            Assert.True(result);

            var remainingSessions = context.Sessions.Where(s => s.BSN == 12345).ToList();
            Assert.Single(remainingSessions); // Only the non-expired session should remain

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }
        [Fact]
        public async Task RemoveExpiredSessions_NoExpiredSessions_ReturnsFalse()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new SessionRepository(context);

            // Act
            var result = await repository.RemoveExpiredSessions(67890);

            // Assert
            Assert.False(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }
    }
}
