using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.Referral;

public class Referral
{
    [Key]
    public int ReferralId { get; set; }

    [Required]
    public required int PatientBSN { get; set; }

    [ForeignKey("BSN")]
    public required Patient Patient { get; set; } // Navigatie-eigenschap naar Patient

    [Required]
    public required int MedicalProfessionalBSN { get; set; }

     [Required]
    [ForeignKey("MedicalProfessionalBSN")]
    public required MedicalProfessional MedicalProfessional { get; set; } // Navigatie-eigenschap naar MedicalProfessional

    [Required]
    [MaxLength(255)]
    public required string ReferredTo { get; set; }

    [Required]
    public required string ReasonForReferral { get; set; }

    [Required]
    public DateTime DateOfReferral { get; set; }

    public int ReferralStatus { get; set; } // Dit is waarschijnlijk een enum, dit kun je later aanpassen
}

