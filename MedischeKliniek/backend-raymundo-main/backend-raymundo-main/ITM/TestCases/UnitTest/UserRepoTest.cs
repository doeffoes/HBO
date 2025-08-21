using DataAccess.Repositories.UserRepository;
using DataAccess.Entities.User;
using Microsoft.EntityFrameworkCore;
using DataAccess.DbConnection;

namespace UnitTest
{
    public class UserRepositoryTests
    {
        private readonly UserRepository _repository;
        private readonly AppDbContext _context;

        public UserRepositoryTests()
        {
            // Use an in-memory database for testing
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb9")
                .Options;

            // Initialize the AppDbContext with the in-memory options
            _context = new AppDbContext(options);
            _context.Database.EnsureDeletedAsync();
            // Seed data into the in-memory database
            _context.Users!.AddRange(
                new User
                {
                    UserName = "testuser",
                    BSN = 12345,
                    FirstName = "Test",
                    LastName = "User",
                    UserType = "Standard",
                    ProfilePicture = "profile1.jpg",
                    PhoneNumber = 123456789,
                    StreetName = "Test Street",
                    AddressNumber = "1",
                    City = "Test City",
                    PostalCode = "12345",
                    CountryOfResidence = "Test Country",
                    InsurancePolicy = "Policy123",
                    Province = "Test Province"
                },
                new User
                {
                    UserName = "john_doe",
                    BSN = 67890,
                    FirstName = "John",
                    LastName = "Doe",
                    UserType = "Standard",
                    ProfilePicture = "profile2.jpg",
                    PhoneNumber = 987654321,
                    StreetName = "Doe Street",
                    AddressNumber = "2",
                    City = "Doe City",
                    PostalCode = "67890",
                    CountryOfResidence = "Doe Country",
                    InsurancePolicy = "Policy456",
                    Province = "Doe Province"
                }
            );
            _context.SaveChanges();

            // Initialize the repository with the in-memory _context
            _repository = new UserRepository(_context);
        }

        [Fact]
        public async Task GetUserByBSN_ValidBSN_ReturnsUser()
        {
            // Arrange
            var bsn = 12345;

            // Act
            var result = await _repository.GetUserByBSN(bsn);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(bsn, result.BSN);

            await _context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetUserByUsername_ValidUsername_ReturnsUser()
        {
            // Arrange
            var username = "testuser";

            // Act
            var result = await _repository.GetUserByUsername(username);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(username, result.UserName);

            await _context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task CreateUser_ValidUser_ReturnsTrue()
        {
            // Arrange
            var newUser = new User
            {
                UserName = "newuser",
                BSN = 11223,
                FirstName = "New",
                LastName = "User",
                UserType = "Standard",
                ProfilePicture = "profile3.jpg",
                PhoneNumber = 123123123,
                StreetName = "New Street",
                AddressNumber = "3",
                City = "New City",
                PostalCode = "11223",
                CountryOfResidence = "New Country",
                InsurancePolicy = "Policy789",
                Province = "New Province"
            };

            // Act
            var result = await _repository.CreateUser(newUser);

            // Assert
            Assert.True(result);
            var createdUser = await _context.Users!.FirstOrDefaultAsync(u => u.UserName == "newuser");
            Assert.NotNull(createdUser);
            Assert.Equal("newuser", createdUser.UserName);

            await _context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task UserExists_ExistingUsername_ReturnsTrue()
        {
            // Arrange
            var username = "testuser";

            // Act
            var result = await _repository.UserExists(username);

            // Assert
            Assert.True(result);

            await _context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task UserExists_NonExistingUsername_ReturnsFalse()
        {
            // Arrange
            var username = "non_existing_user";

            // Act
            var result = await _repository.UserExists(username);

            // Assert
            Assert.False(result);

            await _context.Database.EnsureDeletedAsync();
        }
    }
}
