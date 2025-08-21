using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;
using ITM.Interfaces;
using ITM.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ITM.Controllers
{
    [Route("api/patient")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [Authorize(Policy = "RequirePatientRole")]
        [HttpGet("prescription/{BSN}")]
        public async Task<IActionResult> GetPatientPresciption([FromRoute] int BSN, [FromQuery] QueryObject queryObject)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var patientDto = await _patientService.GetPrescription(BSN, queryObject);

            if (patientDto == null)
            {
                return NotFound("No prescriptions found for this patient");
            }

            return Ok(patientDto);
        }
    }
}