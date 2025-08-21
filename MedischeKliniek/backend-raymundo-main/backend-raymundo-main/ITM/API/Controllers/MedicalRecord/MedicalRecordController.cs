/// <summary>
/// Controller for handling medical record related operations.
/// </summary>
/// <param name="medicalRecordService">Service for managing medical records.</param>
///
/// <remarks>
/// This controller provides endpoints to manage medical records.
/// </remarks>
///
/// <response code="200">Returns the medical records for the specified patient.</response>
/// <response code="404">If the medical records are not found.</response>
///
/// <example>
/// GET: api/MedicalRecord/patient/{patientBSN}
/// </example>
///
/// <exception cref="KeyNotFoundException">Thrown when medical records are not found.</exception>
using DTOs.MedicalRecord;
using Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers.MedicalRecord
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalRecordController(IMedicalRecordService medicalRecordService) : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService = medicalRecordService;

        [Authorize(Policy = "RequirePatientRole")]
        [HttpGet("patient/{patientBSN}")]
        public async Task<ActionResult<MedicalRecordDTO>> GetMedicalRecordByPatientBSN(int patientBSN)
        {
            try
            {
                var medicalRecord = await _medicalRecordService!.GetMedicalRecordByPatientBSN(patientBSN);

                if (medicalRecord == null)
                {
                    return NotFound("Medical records not found");
                }
                return Ok(medicalRecord);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Medical records not found");
            }
        }
    }
}
