using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.Referral;

public class Referral
{
    [Key]
    public int ReferralId { get; set; }

    [Required]
    public int PatientBSN { get; set; }

    [ForeignKey("PatientBSN")]
    public required Patient.Patient Patient { get; set; } // Navigatie-eigenschap naar Patient

    [Required]
    public int MedicalProfessionalBSN { get; set; }

    [Required]
    [ForeignKey("MedicalProfessionalBSN")]
    public required MedicalProfessional.MedicalProfessional MedicalProfessional { get; set; } // Navigatie-eigenschap naar MedicalProfessional

    [Required]
    [MaxLength(255)]
    public required string ReferredTo { get; set; }

    [Required]
    public required string ReasonForReferral { get; set; }

    [Required]
    public DateTime DateOfReferral { get; set; }

    public int ReferralStatus { get; set; }
}

