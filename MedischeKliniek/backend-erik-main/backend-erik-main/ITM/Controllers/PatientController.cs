using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ITM.Mappers;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;
using ITM.Interfaces;
using Lionsgate_setup.src.model.User;
using ITM.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ITM.Controllers
{
    [Route("api/patient")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _patientService;
        private readonly IAuthenticationRepository _authRepository;

        public PatientController(
            IPatientRepository patientService,
            IAuthenticationRepository authRepository)
        {
            _patientService = patientService;
            _authRepository = authRepository;
        }

        [Authorize(Policy = "RequirePatientRole")]
        [HttpGet("prescription/{BSN}")]
        public async Task<IActionResult> GetPatientPresciption([FromRoute] int BSN, [FromQuery] QueryObject queryObject)
        {
            Console.WriteLine($"Received request for BSN: {BSN}, PageNumber: {queryObject.PageNumber}, PageSize: {queryObject.PageSize}");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var prescriptionsPatient = await _patientService.FindByIdAsync(BSN, queryObject);

            var patientDto = prescriptionsPatient.Items.Select(p => p?.ToPrescriptionDto());

            if (patientDto == null)
            {
                return NotFound("No prescriptions found for this patient");
            }

            return Ok(patientDto);
        }
    }
}