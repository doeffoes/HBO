// Purpose: DTO for Registering a new user.
using System.ComponentModel.DataAnnotations;

namespace DTOs.Register;

public class RegisterDTO
{

    [Required]
    public int BSN { get; set; }
    [Required]
    public string? FirstName { get; set; }
    [Required]
    public string? LastName { get; set; }
    [Required]
    public string? UserName { get; set; }
    public string? ProfilePicture { get; set; }
    [Required]
    public int PhoneNumber { get; set; }
    [Required]
    public string? StreetName { get; set; }
    [Required]
    public string? AddressNumber { get; set; }
    [Required]
    public string? Password { get; set; }
    [Required]
    public string? City { get; set; }
    [Required]
    public string? PostalCode { get; set; }
    [Required]
    public string? CountryOfResidence { get; set; }
    [Required]
    public string? InsurancePolicy { get; set; }
    [Required]
    public string? UserType { get; set; }

    [Required]
    public string? Province { get; set; }
}
