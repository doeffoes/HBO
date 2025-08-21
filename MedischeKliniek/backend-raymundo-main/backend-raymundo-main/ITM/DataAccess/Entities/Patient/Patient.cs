using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccess.Entities.MedicalProfessional;

namespace DataAccess.Entities.Patient;

public class Patient
{
    [Key]
    public int BSN { get; set; }

    [ForeignKey("BSN")]
    public required User.User User { get; set; } // Navigatieproperty naar User

    public string? Allergies { get; set; }

    [Required]
    public required string MedicalHistory { get; set; }

    [MaxLength(5)]
    public string? BloodType { get; set; }

    [Required]
    public int Height { get; set; }

    [Required]
    public decimal Weight { get; set; }

    public string? CurrentMedications { get; set; }

    public string? SmokingStatus { get; set; }

    public string? AlcoholConsumption { get; set; }

    public string? DrugConsumption { get; set; }

    public string? ExerciseRoutine { get; set; }

    [Required]
    public int PrimaryPhysician { get; set; }

    [ForeignKey("PrimaryPhysician")]
    public required MedicalProfessional.MedicalProfessional Physician { get; set; } // Navigatieproperty naar MedicalProfessional

    [Required]
    public DateTime DateOfRegistration { get; set; }

    public string? FamilyHistory { get; set; }
}
