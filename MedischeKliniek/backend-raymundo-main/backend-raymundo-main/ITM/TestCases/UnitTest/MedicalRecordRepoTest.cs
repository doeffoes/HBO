using DataAccess.DbConnection;
using DataAccess.Entities.MedicalRecord;
using DataAccess.Entities.Patient;
using DataAccess.Entities.MedicalProfessional;
using DataAccess.Repositories.MedicalRecordRepo;
using Microsoft.EntityFrameworkCore;

namespace UnitTest.Repositories
{
    public class MedicalRecordRepositoryTest
    {
        private async Task<AppDbContext> CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase2")
                .Options;

            var context = new AppDbContext(options);
            // Ensure the database is deleted before seeding new data
            await context.Database.EnsureDeletedAsync();
            // Seed data
            var users = new List<DataAccess.Entities.User.User>
            {
                new DataAccess.Entities.User.User
                {
                    BSN = 12346,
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
                    BSN = 67890,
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
                }
            };

            var medicalProfessionals = new List<MedicalProfessional>
            {
                new MedicalProfessional
                {
                    BSN = 67890,
                    User = users[1],
                    DegreesAndCertifications = "md",
                    LanguagesSpoken = "English",
                    ContactEmail = "doctora@example.com",
                    OfficePhone = "123-456-7890",
                    ClinicAddress = "123 Clinic St.",
                    Specialties = "KANO"
                }
            };

            var patients = new List<Patient>
            {
                new Patient
                {
                    BSN = 12346,
                    User = users[0],
                    MedicalHistory = "HistoryA",
                    Height = 180,
                    Weight = 75,
                    PrimaryPhysician = 67890,
                    Physician = medicalProfessionals[0],
                    DateOfRegistration = DateTime.Now
                }
            };

            var medicalRecords = new List<MedicalRecord>
            {
                new MedicalRecord
                {
                    Patient = patients[0],
                    MedicalProfessional = medicalProfessionals[0],
                    DateOfRecord = DateTime.Now,
                    Diagnosis = "DiagnosisA",
                    Treatment = "TreatmentA"
                }
            };

            await context.Users!.AddRangeAsync(users);
            await context.MedicalProfessionals!.AddRangeAsync(medicalProfessionals);
            await context.Patients!.AddRangeAsync(patients);
            await context.MedicalRecords!.AddRangeAsync(medicalRecords);
            await context.SaveChangesAsync();

            return context;
        }

        [Fact]
        public async Task GetAllMedicalRecords_ReturnsAllRecords()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new MedicalRecordRepository(context);

            // Act
            var result = await repository.GetAllMedicalRecords();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Contains(result, mr => mr.Diagnosis == "DiagnosisA");

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_ValidBSN_ReturnsCorrectRecord()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new MedicalRecordRepository(context);

            // Act
            var result = await repository.GetMedicalRecordByPatientBSN(12346);
            var medicalRecordCount = await context.MedicalRecords!.CountAsync();
            Console.WriteLine($"Total medical records: {medicalRecordCount}");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TreatmentA", result!.Treatment);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_InvalidBSN_ReturnsNull()
        {
            // Arrange
            var context = await CreateInMemoryDbContext();
            var repository = new MedicalRecordRepository(context);

            // Act
            var result = await repository.GetMedicalRecordByPatientBSN(99999);

            // Assert
            Assert.Null(result);

            // Cleanup
            await context.Database.EnsureDeletedAsync();
        }
    }
}