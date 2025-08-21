using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Account;
using api.Interfaces;
using ITM.Service;
using ITM.Dtos;
using ITM.Mappers;
using Lionsgate_setup.src.model.Passwords;
using Lionsgate_setup.src.model.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ITM.Interfaces;
using ITM.Interfaces.Service;

namespace ITM.Controllers
{
    [Authorize(Policy = "RequirePatientRole")]
    [Route("api/health-overview")]
    [ApiController]
    public class HealthOverviewController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IAuthenticationRepository _authRepository;
        private readonly IHealthDataService _healthDataService;

        public HealthOverviewController(
            ApplicationDBContext context,
            IAuthenticationRepository authRepository,
            IHealthDataService healthDataService)
        {
            _context = context;
            _authRepository = authRepository;
        }

        [HttpGet("healthdata")]
        public async Task<IActionResult> GetHealthData()
        {
            try
            {
                var healthData = await _healthDataService.GetHealthDataAsync();
                return Ok(healthData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching health data", details = ex.Message });
            }
        }
    }
}