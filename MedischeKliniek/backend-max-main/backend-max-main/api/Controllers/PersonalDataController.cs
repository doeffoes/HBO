using Microsoft.AspNetCore.Mvc;
using api.Dtos;
using api.Service;
using Microsoft.AspNetCore.Authorization;


[ApiController]
[Route("api/personal-data")] // Defines the base route for the controller
[Authorize]
public class PersonalDataController : ControllerBase
{
    private readonly PersonalDataService _personalDataService;

    // Constructor to inject the PersonalDataService dependency
    public PersonalDataController(PersonalDataService personalDataService)
    {
        _personalDataService = personalDataService;
    }

    // HTTP GET method to fetch personal data for a given username
    [HttpGet("{username}")]
    public async Task<ActionResult<PersonalDataDTO>> GetPersonalData([FromRoute] string username)
    {
        // Validate the username parameter
        if (string.IsNullOrWhiteSpace(username))
        {
            return BadRequest(new { message = "Username cannot be empty." });
        }

        try
        {
            // Call the service to fetch personal data
            var userData = await _personalDataService.GetPersonalDataAsync(username);

            // Return 404 if no user data is found
            if (userData == null)
            {
                return NotFound(new { message = $"No data found for username: {username}" });
            }

            // Return the user data with a 200 OK response
            return Ok(userData);
        }
        catch (KeyNotFoundException knfEx)
        {
            // Return 404 if the service throws a KeyNotFoundException
            return NotFound(new { message = knfEx.Message });
        }
        catch (Exception ex)
        {
            // Return 500 for any other exceptions
            return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
        }
    }

    [HttpPut("{username}")]
    [Consumes("application/json", "application/json-patch+json")]
    public async Task<IActionResult> UpdatePersonalData([FromRoute] string username, [FromBody] PersonalDataDTO personalDataDTO)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updatedData = await _personalDataService.UpdatePersonalDataAsync(personalDataDTO);
            return Ok(updatedData);
        }
        catch (KeyNotFoundException knfEx)
        {
            return NotFound(new { message = $"User with username '{username}' not found.", details = knfEx.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An unexpected error occurred while updating personal data.", details = ex.Message });
        }
    }

    [HttpGet("session")]
    public async Task<ActionResult<PersonalDataDTO>> GetPersonalDataFromSession()
    {
        try
        {
            var userName = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(userName))
            {
                return Unauthorized(new { message = "User is not logged in or session has expired." });
            }

            var userData = await _personalDataService.GetPersonalDataAsync(userName);

            if (userData == null)
            {
                return NotFound(new { message = "No data found for the current session user." });
            }

            return Ok(userData);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving personal data.", details = ex.Message });
        }
    }
}