/*
<summary>
    Contains the MedicalProfessionalController class which is responsible for handling requests to the MedicalProfessional endpoint.
</summary>

<param name="logger">The logger instance for logging information.</param>
<param name="medicalProfessional">The service interface for medical professional operations.</param>

<summary>
    Retrieves medical professionals associated with a specific patient BSN.
</summary>
<param name="patientBSN">The BSN of the patient to retrieve medical professionals for.</param>
<returns>A list of medical professionals associated with the specified patient BSN.</returns>
<response code="200">Returns the list of medical professionals.</response>
<response code="404">If no medical professionals are found for the specified patient BSN.</response>
*/
using Microsoft.AspNetCore.Mvc;
using DTOs.MedicalProfessional;
using Service.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers.MedicalProfessional
{
    [ApiController]
    [Route("[controller]")]
    public class MedicalProfessionalController(ILogger<MedicalProfessionalController> logger, IMedicalProfessionalService medicalProfessional) : ControllerBase
    {
        private readonly ILogger<MedicalProfessionalController> _logger = logger;
        private readonly IMedicalProfessionalService _medicalProfessional = medicalProfessional;

        [Authorize(Policy = "RequirePatientRole")]
        [HttpGet("{patientBSN}", Name = "GetMedicalProfessionaL")]
        public async Task<ActionResult<List<MedicalProfessionalDTO>>> GetMedicalProfessional(int patientBSN)
        {
            try
            {
                var medicalProfessionals = await _medicalProfessional.GetMedicalProfessionalsByPatientBSN(patientBSN);
                if (medicalProfessionals == null || medicalProfessionals.Count == 0)
                {
                    return NotFound("Medical professionals not found");
                }
                return Ok(medicalProfessionals);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Medical professional not found");
            }
        }
    }
}
