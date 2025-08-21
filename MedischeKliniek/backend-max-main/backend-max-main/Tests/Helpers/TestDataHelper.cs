using System;
using api.Data;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.MedicalProfessionals;

namespace Tests.Helpers
{
    public static class TestDataHelper
    {
        public static void SeedTestData(ApplicationDBContext context)
        {
            var appUser = new AppUser
            {
                BSN = 123456789,
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                UserName = "johndoe",
                PhoneNumber = 1234567890,
                StreetName = "Main Street",
                AddressNumber = "123",
                City = "Testville",
                Province = Province.Utrecht,
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                ICEContactName = "Jane Doe",
                ICEContactPhone = "987654321",
                LastLogin = DateTime.Now.AddDays(-1),
                ProfilePicture = "profile.jpg",
                InsurancePolicy = "HealthInsurance123"
            };

            var medicalProfessional = new MedicalProfessional
            {
                BSN = 123456789,
                User = appUser,
                ContactEmail = "doctor@example.com",
                OfficePhone = "555-1234",
                DegreesAndCertifications = "MD",
                LicenseExpiryDate = DateTime.Now.AddYears(1),
                LanguagesSpoken = "English, Dutch",
                Specialties = "General Medicine",
                ReviewRating = 4.5m,
                ClinicAddress = "123 Health St, Anytown, Netherlands"
            };

            context.Users.Add(appUser);
            context.MedicalProfessionals.Add(medicalProfessional);
            context.SaveChanges();
        }
    }
}