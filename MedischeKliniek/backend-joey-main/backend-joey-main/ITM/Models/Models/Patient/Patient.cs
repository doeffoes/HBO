using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.User;

namespace Lionsgate_setup.src.model.Patients;

public class Patient
{
    [Key]
    [Range(100000000, 999999999)]
    public required int BSN { get; set; } // Primaire sleutel

    [Key, ForeignKey("BSN")]
    public required AppUser User { get; set; } // Navigatieproperty naar User

    public string? Allergies { get; set; }

    [Required]
    public required string MedicalHistory { get; set; }

    [MaxLength(5)]
    public BloodType? BloodType { get; set; } // Enum gebruikt voor BloodType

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
    public required int PrimaryPhysician { get; set; }

    [ForeignKey("PrimaryPhysician")]
    public required MedicalProfessional Physician { get; set; } // Navigatieproperty naar MedicalProfessional

    [Required]
    public DateTime DateOfRegistration { get; set; }

    public string? FamilyHistory { get; set; }
}


public enum BloodType
{
    APlus = 0,
    AMinus = 1,
    BPlus = 2,
    BMinus = 3,
    ABPlus = 4,
    ABMinus = 5,
    OPlus = 6,
    OMinus = 7
}
