using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using api.Dtos;
using api.Service;
using api.Repository;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Microsoft.Extensions.Logging;
using Tests.Helpers;
using api.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using api.Interfaces;

public class PersonalDataServiceTests
{
    // Test voor GetPersonalDataAsync
    [Fact]
    public async Task GetPersonalDataAsync_ShouldReturnCorrectName()
    {
        // Arrange: Maak de mock repository en gebruikersgegevens
        var mockRepository = new Mock<IPersonalDataService>();
        var userName = "JohnDoe";
        var mockUser = new AppUser
        {
            BSN = 12345,
            FirstName = "John",
            LastName = "Doe",
            UserName = userName,
            DateOfBirth = new DateTime(1990, 1, 1),
            StreetName = "Main St",
            AddressNumber = "123",
            City = "Anytown",
            PostalCode = "1234AB",
            CountryOfResidence = "Netherlands",
            PhoneNumber = 1234567890,
            ICEContactName = "Jane Doe",
            ICEContactPhone = "987654321",
            LastLogin = DateTime.Now.AddDays(-1),
            ProfilePicture = "profile.jpg",
            InsurancePolicy = "HealthInsurance123"
        };

        var mockMedicalProfessional = new MedicalProfessional
        {
            BSN = 12345,
            User = mockUser,
            ContactEmail = "doctor@example.com",
            OfficePhone = "555-1234",
            DegreesAndCertifications = "MD",
            LicenseExpiryDate = DateTime.Now.AddYears(1),
            LanguagesSpoken = "English, Dutch",
            Specialties = "General Medicine",
            ReviewRating = 4.5m,
            ClinicAddress = "123 Health St, Anytown, Netherlands"
        };

        // Setup de mock repository methoden om de mock gegevens terug te geven
        mockRepository.Setup(repo => repo.GetUserByUserNameAsync(userName)).ReturnsAsync(mockUser);
        mockRepository.Setup(repo => repo.GetMedicalProfessionalByBSNAsync(mockUser.BSN)).ReturnsAsync(mockMedicalProfessional);

        // Maak een mock logger
        var mockLogger = new Mock<ILogger<PersonalDataService>>();
        var personalDataService = new PersonalDataService(mockRepository.Object, mockLogger.Object);

        // Act: Roep de service methode aan
        var result = await personalDataService.GetPersonalDataAsync(userName);

        // Assert: Verifieer het resultaat
        Assert.Equal(userName, result.UserName);
        Assert.Equal("John Doe", result.PersonalName);
    }
}
