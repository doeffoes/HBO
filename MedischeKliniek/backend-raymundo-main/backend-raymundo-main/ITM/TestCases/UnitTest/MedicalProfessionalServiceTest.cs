using Moq;
using Service.MedicalProfessional;
using DataAccess.Repositories.Interfaces;
using DataAccess.Entities.MedicalProfessional;
using DataAccess.Entities.User;

namespace UnitTest
{
    public class MedicalProfessionalServiceTest
    {
        private readonly Mock<IMedicalProfessionalRepository> _mockRepository;
        private readonly MedicalProfessionalService _service;

        public MedicalProfessionalServiceTest()
        {
            _mockRepository = new Mock<IMedicalProfessionalRepository>();
            _service = new MedicalProfessionalService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetMedicalProfessionalsByPatientBSN_ValidPatientBSN_ReturnsMedicalProfessionals()
        {
            // Arrange
            int patientBSN = 123456789;
            var medicalProfessionals = new List<MedicalProfessional>
            {
                new() {
                    Specialties = "Cardiology",
                    User = new User
                    {
                        FirstName = "John",
                        LastName = "Doe",
                        UserName = "johndoe",
                        UserType = "Doctor",
                        ProfilePicture = "profilepic.jpg",
                        PhoneNumber = 123-456-7890,
                        StreetName = "Main St",
                        AddressNumber = "123",
                        City = "Anytown",
                        PostalCode = "12345",
                        CountryOfResidence = "USA",
                        InsurancePolicy = "Policy123"
                    },
                    DegreesAndCertifications = "MD",
                    LanguagesSpoken = "English",
                    ContactEmail = "john.smith@example.com",
                    OfficePhone = "123-456-7890",
                    ClinicAddress = "123 Cardiology St."
                },
                new() {
                    Specialties = "Neurology",
                    User = new User
                    {
                        FirstName = "Jane",
                        LastName = "Doe",
                        UserName = "janedoe",
                        UserType = "Doctor",
                        ProfilePicture = "profilepic2.jpg",
                        PhoneNumber = 986543210,
                        StreetName = "Second St",
                        AddressNumber = "456",
                        City = "Othertown",
                        PostalCode = "67890",
                        CountryOfResidence = "USA",
                        InsurancePolicy = "Policy456"
                    },
                    DegreesAndCertifications = "MD",
                    LanguagesSpoken = "English",
                    ContactEmail = "jane.jones@example.com",
                    OfficePhone = "098-765-4321",
                    ClinicAddress = "456 Neurology Ave."
                }
            };
            _mockRepository.Setup(repo => repo.GetMedicalProfessionalsByPatientBSN(patientBSN))
                .ReturnsAsync(medicalProfessionals);

            // Act
            var result = await _service.GetMedicalProfessionalsByPatientBSN(patientBSN);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("John", result[0].FirstName);
            Assert.Equal("Jane", result[1].FirstName);
        }

        [Fact]
        public async Task GetMedicalProfessionalsByPatientBSN_InvalidPatientBSN_ThrowsKeyNotFoundException()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockRepository.Setup(repo => repo.GetMedicalProfessionalsByPatientBSN(patientBSN))
                .ReturnsAsync(new List<MedicalProfessional>());

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetMedicalProfessionalsByPatientBSN(patientBSN));
        }
    }
}