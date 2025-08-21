using API.Controllers.MedicalProfessional;
using DTOs.MedicalProfessional;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Service.Interfaces;

namespace UnitTest
{
    public class MedicalProfessionalControllerTest
    {
        private readonly Mock<ILogger<MedicalProfessionalController>> _mockLogger;
        private readonly Mock<IMedicalProfessionalService> _mockService;
        private readonly MedicalProfessionalController _controller;

        public MedicalProfessionalControllerTest()
        {
            _mockLogger = new Mock<ILogger<MedicalProfessionalController>>();
            _mockService = new Mock<IMedicalProfessionalService>();
            _controller = new MedicalProfessionalController(_mockLogger.Object, _mockService.Object);
        }

        [Fact]
        public async Task GetMedicalProfessional_ValidPatientBSN_ReturnsOkResult()
        {
            // Arrange
            int patientBSN = 123456789;
            var medicalProfessionals = new List<MedicalProfessionalDTO>
            {
                new MedicalProfessionalDTO { FirstName = "John", LastName = "Smith", Specialties =  "Cardiology" , ReviewRating = 4, ContactEmail = "dr.smith@example.com", OfficePhone = "123-456-7890" },
                new MedicalProfessionalDTO { FirstName = "Jane", LastName = "Jones", Specialties = "Neurology", ReviewRating = 4, ContactEmail = "dr.jones@example.com", OfficePhone = "098-765-4321" }
            };
            _mockService.Setup(service => service.GetMedicalProfessionalsByPatientBSN(patientBSN))
                .ReturnsAsync(medicalProfessionals);

            // Act
            var result = await _controller.GetMedicalProfessional(patientBSN);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<List<MedicalProfessionalDTO>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetMedicalProfessional_InvalidPatientBSN_ReturnsNotFoundResult()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockService.Setup(service => service.GetMedicalProfessionalsByPatientBSN(patientBSN))!
                .ReturnsAsync((List<MedicalProfessionalDTO>)null!);

            // Act
            var result = await _controller.GetMedicalProfessional(patientBSN);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetMedicalProfessional_NoMedicalProfessionalsFound_ReturnsNotFoundResult()
        {
            // Arrange
            int patientBSN = 123456789;
            var medicalProfessionals = new List<MedicalProfessionalDTO>();
            _mockService.Setup(service => service.GetMedicalProfessionalsByPatientBSN(patientBSN))
                .ReturnsAsync(medicalProfessionals);

            // Act
            var result = await _controller.GetMedicalProfessional(patientBSN);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetMedicalProfessional_ServiceThrowsKeyNotFoundException_ReturnsNotFoundResult()
        {
            // Arrange
            int patientBSN = 123456789;
            _mockService.Setup(service => service.GetMedicalProfessionalsByPatientBSN(patientBSN))
                .ThrowsAsync(new KeyNotFoundException());

            // Act
            var result = await _controller.GetMedicalProfessional(patientBSN);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}