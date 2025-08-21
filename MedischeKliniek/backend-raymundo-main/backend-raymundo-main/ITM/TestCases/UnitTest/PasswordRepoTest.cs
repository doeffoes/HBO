using DataAccess.DbConnection;
using DataAccess.Entities.Passwords;
using DataAccess.Entities.User;
using DataAccess.Repositories.PasswordRepository;
using Microsoft.EntityFrameworkCore;

namespace UnitTest
{
    public class PasswordRepositoryTest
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
                FirstName = "John",
                LastName = "Doe",
                UserName = "someuser",
                UserType = "Admin",
                ProfilePicture = "profilepic.jpg",
                PhoneNumber = 1234567890,
                StreetName = "Main St",
                AddressNumber = "123",
                City = "Anytown",
                PostalCode = "12345",
                CountryOfResidence = "Country",
                InsurancePolicy = "Policy123",
                Province = "Province123"
            };

            var password = new Passwords
            {
                BSN = 12345,
                PasswordHash = "hashedpassword",
                Salt = "somesalt",
                User = user
            };

            await context.Users!.AddAsync(user);
            await context.Passwords!.AddAsync(password);
            await context.SaveChangesAsync();

            return context;
        }

        [Fact]
        public async Task GetPasswordByBsn_ValidBsn_ReturnsPassword()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new PasswordRepository(context);

            // Act
            var result = await repository.GetPasswordByBsn(12345);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("hashedpassword", result!.PasswordHash);
            Assert.Equal("somesalt", result.Salt);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetPasswordByBsn_InvalidBsn_ReturnsNull()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new PasswordRepository(context);

            // Act
            var result = await repository.GetPasswordByBsn(67890);

            // Assert
            Assert.Null(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task CreatePassword_ValidPassword_ReturnsTrue()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new PasswordRepository(context);
            var newUser = new User
            {
                BSN = 67890,
                FirstName = "Jane",
                LastName = "Smith",
                UserName = "anotheruser",
                UserType = "User",
                ProfilePicture = "anotherprofilepic.jpg",
                PhoneNumber = 987654310,
                StreetName = "Second St",
                AddressNumber = "456",
                City = "Othertown",
                PostalCode = "67890",
                CountryOfResidence = "AnotherCountry",
                InsurancePolicy = "Policy456",
                Province = "AnotherProvince" // Voeg de ontbrekende eigenschap toe
            };

            var newPassword = new Passwords
            {
                BSN = 67890,
                PasswordHash = "newhashedpassword",
                Salt = "newsalt",
                User = newUser
            };

            // Act
            var result = await repository.CreatePassword(newPassword);

            // Assert
            Assert.True(result);

            var createdPassword = await context.Passwords!.FirstOrDefaultAsync(p => p.BSN == 67890);
            Assert.NotNull(createdPassword);
            Assert.Equal("newhashedpassword", createdPassword!.PasswordHash);
            Assert.Equal("newsalt", createdPassword.Salt);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }
    }
}
