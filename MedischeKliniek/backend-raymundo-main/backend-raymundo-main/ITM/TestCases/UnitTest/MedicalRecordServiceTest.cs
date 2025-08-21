using Moq;
using Service.MedicalRecord;
using DataAccess.Repositories.Interfaces;

namespace UnitTest
{
    public class MedicalRecordServiceTest
    {
        private readonly Mock<IMedicalRecordRepository> _mockRepository;
        private readonly MedicalRecordService _service;

        public MedicalRecordServiceTest()
        {
            _mockRepository = new Mock<IMedicalRecordRepository>();
            _service = new MedicalRecordService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_ValidPatientBSN_ReturnsMedicalRecord()
        {
            // Arrange
            int patientBSN = 123456789;
            var medicalRecord = new DataAccess.Entities.MedicalRecord.MedicalRecord
            {
                RecordId = 1,
                PatientBSN = patientBSN,
                Patient = new DataAccess.Entities.Patient.Patient
                {
                    User = new DataAccess.Entities.User.User
                    {
                        FirstName = "John",
                        LastName = "Doe",
                        UserName = "johndoe",
                        UserType = "Patient",
                        ProfilePicture = "profile.jpg",
                        PhoneNumber = 123456789,
                        StreetName = "Main Street",
                        AddressNumber = "123",
                        City = "Anytown",
                        PostalCode = "12345",
                        CountryOfResidence = "Country",
                        InsurancePolicy = "Policy123"
                    },
                    MedicalHistory = "No known allergies",
                    Physician = new DataAccess.Entities.MedicalProfessional.MedicalProfessional
                    {
                        User = new DataAccess.Entities.User.User
                        {
                            FirstName = "Jane",
                            LastName = "Smith",
                            UserName = "janesmith",
                            UserType = "MedicalProfessional",
                            ProfilePicture = "profile.jpg",
                            PhoneNumber = 987654321,
                            StreetName = "Second Street",
                            AddressNumber = "456",
                            City = "Othertown",
                            PostalCode = "67890",
                            CountryOfResidence = "Country",
                            InsurancePolicy = "Policy456"
                        },
                        DegreesAndCertifications = "MD, PhD",
                        LanguagesSpoken = "English, Spanish",
                        ContactEmail = "jane.smith@hospital.com",
                        OfficePhone = "555-1234",
                        ClinicAddress = "123 Clinic St, Health City",
                        Specialties = "Cardiology, Internal Medicine"
                    }
                },
                MedicalProfessional = new DataAccess.Entities.MedicalProfessional.MedicalProfessional
                {
                    User = new DataAccess.Entities.User.User
                    {
                        FirstName = "Jane",
                        LastName = "Smith",
                        UserName = "janesmith",
                        UserType = "MedicalProfessional",
                        ProfilePicture = "profile.jpg",
                        PhoneNumber = 987654321,
                        StreetName = "Second Street",
                        AddressNumber = "456",
                        City = "Othertown",
                        PostalCode = "67890",
                        CountryOfResidence = "Country",
                        InsurancePolicy = "Policy456"
                    },
                    DegreesAndCertifications = "MD, PhD",
                    LanguagesSpoken = "English, Spanish",
                    ContactEmail = "jane.smith@hospital.com",
                    OfficePhone = "555-1234",
                    ClinicAddress = "123 Clinic St, Health City",
                    Specialties = "Cardiology, Internal Medicine"
                },
                Diagnosis = "Diagnosis 1",
                Treatment = "Treatment 1"
            };
            _mockRepository.Setup(repo => repo.GetMedicalRecordByPatientBSN(patientBSN))
                .ReturnsAsync(medicalRecord);

            // Act
            var result = await _service.GetMedicalRecordByPatientBSN(patientBSN);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(medicalRecord.PatientBSN, result.PatientBSN);
            Assert.Equal(medicalRecord.Diagnosis, result.Diagnosis);
            Assert.Equal(medicalRecord.Treatment, result.Treatment);
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_InvalidPatientBSN_ThrowsKeyNotFoundException()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockRepository.Setup(repo => repo.GetMedicalRecordByPatientBSN(patientBSN))
                .ReturnsAsync((DataAccess.Entities.MedicalRecord.MedicalRecord?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetMedicalRecordByPatientBSN(patientBSN));
        }
    }
}