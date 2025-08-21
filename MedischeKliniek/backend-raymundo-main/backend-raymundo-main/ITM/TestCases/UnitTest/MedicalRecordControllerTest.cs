using API.Controllers.MedicalRecord;
using DTOs.MedicalRecord;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service.Interfaces;

namespace UnitTest
{
    public class MedicalRecordControllerTest
    {
        private readonly Mock<IMedicalRecordService> _mockService;
        private readonly MedicalRecordController _controller;

        public MedicalRecordControllerTest()
        {
            _mockService = new Mock<IMedicalRecordService>();
            _controller = new MedicalRecordController(_mockService.Object);
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_ValidPatientBSN_ReturnsOkResult()
        {
            // Arrange
            int patientBSN = 123456789;
            var medicalRecord = new MedicalRecordDTO
            {
                PatientBSN = patientBSN,
                PatientName = "John Doe",
                MedicalProfessionalName = "Dr. Smith",
                Diagnosis = "Flu",
                Treatment = "Rest and hydration"
            };
            _mockService.Setup(service => service.GetMedicalRecordByPatientBSN(patientBSN))
                .ReturnsAsync(medicalRecord);

            // Act
            var result = await _controller.GetMedicalRecordByPatientBSN(patientBSN);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<MedicalRecordDTO>(okResult.Value);
            Assert.Equal(medicalRecord.PatientName, returnValue.PatientName);
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_InvalidPatientBSN_ReturnsNotFoundResult()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockService.Setup(service => service.GetMedicalRecordByPatientBSN(patientBSN))
                .ReturnsAsync((MedicalRecordDTO?)null);

            // Act
            var result = await _controller.GetMedicalRecordByPatientBSN(patientBSN);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_NoMedicalRecordFound_ReturnsNotFoundResult()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockService.Setup(service => service.GetMedicalRecordByPatientBSN(patientBSN))
                .ReturnsAsync((MedicalRecordDTO?)null);

            // Act
            var result = await _controller.GetMedicalRecordByPatientBSN(patientBSN);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetMedicalRecordByPatientBSN_ServiceThrowsKeyNotFoundException_ReturnsNotFoundResult()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockService.Setup(service => service.GetMedicalRecordByPatientBSN(patientBSN))
                .ThrowsAsync(new KeyNotFoundException());

            // Act
            var result = await _controller.GetMedicalRecordByPatientBSN(patientBSN);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}