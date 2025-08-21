using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.Patients;
using Microsoft.AspNetCore.Identity;

namespace Lionsgate_setup.src.model.User;

public class AppUser
{
    [Key]
    public required int BSN { get; set; }

    [Required]
    [MaxLength(255)]
    public required string FirstName { get; set; }

    [MaxLength(255)]
    public string? MiddleNames { get; set; }

    [Required]
    [MaxLength(255)]
    public required string LastName { get; set; }

    [Required]
    public DateTime DateOfBirth { get; set; }

    public int Age { get; set; }

    [Required]
    [MaxLength(16)]
    public required string UserName { get; set; }

    [Required]
    public UserType UserType { get; set; } // Enum gebruikt voor UserType

    [MaxLength(255)]
    public string? ICEContactName { get; set; }

    [MaxLength(20)]
    public string? ICEContactPhone { get; set; }

    [Required]
    public required string ProfilePicture { get; set; }

    [Required]
    public DateTime CreateTime { get; set; }

    public DateTime? LastLogin { get; set; }

    [Required]
    [MaxLength(20)]
    public required int PhoneNumber { get; set; }

    [Required]
    [MaxLength(255)]
    public required string StreetName { get; set; }

    [Required]
    [MaxLength(255)]
    public required string AddressNumber { get; set; }

    [Required]
    [MaxLength(255)]
    public required string City { get; set; }

    [Required]
    [MaxLength(7)]
    public required string PostalCode { get; set; }

    [Required]
    public Province Province { get; set; } // Enum gebruikt voor Province

    [Required]
    [MaxLength(255)]
    public required string CountryOfResidence { get; set; }

    [Required]
    [MaxLength(255)]
    public required string InsurancePolicy { get; set; }

    public string? MaritalStatus { get; set; }

    public Patient? Patient { get; set; }

}

public enum UserType
{
    Patient = 0,
    MedicalProfessional = 1,
    Dentist = 2,
    Admin = 3
}

public enum Province
{
    Groningen = 0,
    Friesland = 1,
    Drenthe = 2,
    Overijssel = 3,
    Flevoland = 4,
    Gelderland = 5,
    Utrecht = 6,
    NoordHolland = 7,
    ZuidHolland = 8,
    Zeeland = 9,
    NoordBrabant = 10,
    Limburg = 11
}