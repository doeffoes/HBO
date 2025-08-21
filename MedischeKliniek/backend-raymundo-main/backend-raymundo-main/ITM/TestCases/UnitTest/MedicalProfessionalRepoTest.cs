using DataAccess.DbConnection;
using DataAccess.Entities.MedicalProfessional;
using DataAccess.Entities.Patient;
using DataAccess.Repositories.MedicalProfessional;
using Microsoft.EntityFrameworkCore;

namespace UnitTest
{
    public class MedicalProfessionalRepositoryTest
    {
        private async Task<AppDbContext> CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            var context = new AppDbContext(options);

            // Ensure the database is deleted before seeding new data
            await context.Database.EnsureDeletedAsync();

            // Seed data
            var users = new List<DataAccess.Entities.User.User>
            {
                new DataAccess.Entities.User.User
                {
                    BSN = 12345,
                    UserName = "PatientA",
                    FirstName = "FirstA",
                    LastName = "LastA",
                    UserType = "Patient",
                    ProfilePicture = "ProfileA",
                    PhoneNumber = 1234567890,
                    StreetName = "StreetA",
                    AddressNumber = "1",
                    City = "CityA",
                    PostalCode = "12345",
                    CountryOfResidence = "CountryA",
                    InsurancePolicy = "PolicyA",
                    Province = "ProvinceA"
                },
                new DataAccess.Entities.User.User
                {
                    BSN = 67899,
                    UserName = "DoctorA",
                    FirstName = "FirstB",
                    LastName = "LastB",
                    UserType = "MedicalProfessional",
                    ProfilePicture = "ProfileB",
                    PhoneNumber = 1234567890,
                    StreetName = "StreetB",
                    AddressNumber = "2",
                    City = "CityB",
                    PostalCode = "67890",
                    CountryOfResidence = "CountryB",
                    InsurancePolicy = "PolicyB",
                    Province = "ProvinceB"
                },
                new DataAccess.Entities.User.User
                {
                    BSN = 54321,
                    UserName = "DoctorB",
                    FirstName = "FirstC",
                    LastName = "LastC",
                    UserType = "MedicalProfessional",
                    ProfilePicture = "ProfileC",
                    PhoneNumber = 1234567890,
                    StreetName = "StreetC",
                    AddressNumber = "3",
                    City = "CityC",
                    PostalCode = "54321",
                    CountryOfResidence = "CountryC",
                    InsurancePolicy = "PolicyC",
                    Province = "ProvinceC"
                }
            };

            var medicalProfessionals = new List<MedicalProfessional>
            {
                new MedicalProfessional
                {
                    BSN = 67899,
                    User = users[1],
                    DegreesAndCertifications = "md",
                    LanguagesSpoken = "English",
                    ContactEmail = "doctora@example.com",
                    OfficePhone = "123-456-7890",
                    ClinicAddress = "123 Clinic St.",
                    Specialties = "KANO"
                },
                new MedicalProfessional
                {
                    BSN = 54321,
                    User = users[2],
                    DegreesAndCertifications = "PHD",
                    LanguagesSpoken = "English",
                    ContactEmail = "doctorb@example.com",
                    OfficePhone = "123-456-7890",
                    ClinicAddress = "123 Clinic St.",
                    Specialties = "Dentist"
                }
            };

            var patients = new List<Patient>
            {
                new Patient
                {
                    BSN = 12345,
                    User = users[0],
                    MedicalHistory = "HistoryA",
                    Height = 180,
                    Weight = 75,
                    PrimaryPhysician = 67899,
                    Physician = medicalProfessionals[0],
                    DateOfRegistration = DateTime.Now
                }
            };

            await context.Users!.AddRangeAsync(users);
            await context.MedicalProfessionals!.AddRangeAsync(medicalProfessionals);
            await context.Patients!.AddRangeAsync(patients);
            await context.SaveChangesAsync();

            return context;
        }

        [Fact]
        public async Task GetMedicalProfessionalsByPatientBSN_ValidBSN_ReturnsCorrectProfessionals()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new MedicalProfessionalRepository(context);

            // Act
            var result = await repository.GetMedicalProfessionalsByPatientBSN(12345);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Contains(result, mp => mp.User.UserName == "DoctorA");

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetMedicalProfessionalsByPatientBSN_InvalidBSN_ReturnsEmptyList()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new MedicalProfessionalRepository(context);

            // Act
            var result = await repository.GetMedicalProfessionalsByPatientBSN(99999);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }
    }
}