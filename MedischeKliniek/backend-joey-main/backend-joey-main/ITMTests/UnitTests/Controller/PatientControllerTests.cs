using System.Threading.Tasks;
using api.Dtos.Account;
using api.Interfaces;
using ITM.Controllers;
using ITM.Dtos;
using ITM.Helpers;
using ITM.Interfaces;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;


namespace ITMTests.Controller
{
    public class PatientControllerTests
    {
        private readonly Mock<IPatientService> _mockPatientService;
        private readonly PatientController _patientController;

        public PatientControllerTests()
        {
            _mockPatientService = new Mock<IPatientService>();

            _patientController = new PatientController(_mockPatientService.Object);
        }

        [Fact]
        public async Task PatientPresciption_ReturnsOkResult()
        {
            var BSN = 123421;

            var queryObject = new QueryObject
            {
                PageNumber = 2,
                PageSize = 10
            };

            var prescriptions = new List<PrescriptionDto>
                {
                    new PrescriptionDto
                    {
                        PrescriptionId = 1,
                        PatientBSN = 123421,
                        MedicalProfessionalBSN = 1234288,
                        MedicationId = 1,
                        Frequency = "1",
                        Duration = "1",
                        PharmacyInformation = "paracetemol",
                        DateOfIssue = DateTime.Now,
                        StartTraject = DateTime.Now,
                        EndTraject = DateTime.Now.AddDays(2),
                        patient = new PatientDto(),
                        medicalProfessional = new MedicalProfessionalDto(),
                        medication = new MedicationDto()
                    }
                };

            _mockPatientService.Setup(service => service.GetPrescription(BSN, queryObject)).ReturnsAsync(prescriptions);

            var result = await _patientController.GetPatientPresciption(BSN, queryObject);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedData = Assert.IsAssignableFrom<IEnumerable<PrescriptionDto>>(okResult.Value);
            Assert.Equal(prescriptions, returnedData);

        }
    }
}