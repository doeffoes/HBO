using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model;
public class MedicalRecord
{
    [Key]
    public int RecordId { get; set; }

    [Required]
    public required int PatientBSN { get; set; }

    [ForeignKey("PatientBSN")]
    public required Patient Patient { get; set; } // Navigatieproperty naar Patient

    [Required]
    public required int MedicalProfessionalBSN { get; set; }

    [ForeignKey("MedicalProfessionalBSN")]
    public required MedicalProfessional MedicalProfessional { get; set; } // Navigatieproperty naar MedicalProfessional

    [Required]
    public DateTime DateOfRecord { get; set; }

    [Required]
    public required string Diagnosis { get; set; }

    [Required]
    public required string Treatment { get; set; }

    public string? MedicationsPrescribed { get; set; }

    public string? TestResults { get; set; }

    public string? FollowUpRecommendations { get; set; }
}