using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.User;


public class User
{
    [Key]
    public int BSN { get; set; }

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

    [Required]
    [MaxLength(16)]
    public required string UserName { get; set; }

    [Required]
    public required string UserType { get; set; }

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
    public string? Province { get; set; }

    [Required]
    [MaxLength(255)]
    public required string CountryOfResidence { get; set; }

    [Required]
    [MaxLength(255)]
    public required string InsurancePolicy { get; set; }

    public string? MaritalStatus { get; set; }
}