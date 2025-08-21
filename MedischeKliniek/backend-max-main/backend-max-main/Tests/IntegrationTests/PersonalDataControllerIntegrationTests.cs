using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using api.Data;
using api.Repository;
using api.Dtos;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Tests.Helpers;
using api.Service;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Microsoft.Extensions.Logging;
using api.Interfaces;

public class PersonalDataIntegrationTests : IDisposable
{
    private readonly ApplicationDBContext _context;

    public PersonalDataIntegrationTests()
    {
        _context = GetInMemoryDatabaseContext();
        TestDataHelper.SeedTestData(_context);
    }

    private ApplicationDBContext GetInMemoryDatabaseContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDBContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDBContext(options);
    }

    [Fact]
    public async Task GetPersonalDataAsync_ShouldReturnCorrectName()
    {
        // Arrange
        var repository = new PersonalDataRepository(_context);
        var mockLogger = new Mock<ILogger<PersonalDataService>>();
        var service = new PersonalDataService(repository, mockLogger.Object);

        // Act
        var result = await service.GetPersonalDataAsync("johndoe");

        // Assert
        Assert.Equal("johndoe", result.UserName);
        Assert.Equal("John Doe", result.PersonalName);
    }

    [Fact]
    public async Task GetPersonalDataAsync_ShouldReturnNullForNonExistentUser()
    {
        // Arrange
        var repository = new PersonalDataRepository(_context);
        var mockLogger = new Mock<ILogger<PersonalDataService>>();
        var service = new PersonalDataService(repository, mockLogger.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => service.GetPersonalDataAsync("nonexistentuser"));
        Assert.IsType<KeyNotFoundException>(exception.InnerException);
    }

    [Fact]
    public async Task GetPersonalDataAsync_ShouldThrowArgumentExceptionForEmptyUserName()
    {
        // Arrange
        var repository = new PersonalDataRepository(_context);
        var mockLogger = new Mock<ILogger<PersonalDataService>>();
        var service = new PersonalDataService(repository, mockLogger.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => service.GetPersonalDataAsync(string.Empty));
        Assert.IsType<ArgumentException>(exception.InnerException);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    // Test for UpdatePersonalDataAsync
    [Fact]
    public async Task UpdatePersonalDataAsync_ShouldUpdateUserDataSuccessfully()
    {
        // Arrange: Setup in-memory database and seed test data
        var options = new DbContextOptionsBuilder<ApplicationDBContext>()
            .UseInMemoryDatabase("TestDatabase") // Use an in-memory database for testing
            .Options;

        var context = new ApplicationDBContext(options);
        TestDataHelper.SeedTestData(context); // Seed test data using the helper

        var repository = new PersonalDataRepository(context);
        var mockLogger = new Mock<ILogger<PersonalDataService>>();
        var personalDataService = new PersonalDataService(repository, mockLogger.Object);

        // Create a test PersonalDataDTO for input
        var inputDto = new PersonalDataDTO
        {
            UserName = "johndoe",  // Ensure the username matches
            PersonalName = "Max Sijbrnds",
            PhoneNumber = "657801984",
            EmergencyContactName = "John Doe",
            EmergencyContactPhone = "692984497",
            PrimaryDoctorEmail = "doctor@example.com",
            PrimaryDoctorPhone = "6929844",
            Address = "Holland Street, 69, Amsterdam, Noord-Holland, 1234AB, Netherlands",
            DateUpdated = DateTime.Parse("2024-12-18T00:00:00Z").ToString("yyyy-MM-ddTHH:mm:ssZ")
        };

        // Act: Call the update method
        var result = await personalDataService.UpdatePersonalDataAsync(inputDto);

        // Assert: Check if the update was successful
        Assert.NotNull(result);
        Assert.Equal("Max Sijbrnds", result.PersonalName);
        Assert.Equal("657801984", result.PhoneNumber);
        Assert.Equal("johndoe", result.UserName);
    }
}
