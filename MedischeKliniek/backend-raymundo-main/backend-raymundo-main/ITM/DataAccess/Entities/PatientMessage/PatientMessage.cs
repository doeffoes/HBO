using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.PatientMessage;

public class PatientMessage
{
    [Key]
    public int MessageId { get; set; }

    [Required]
    public int PatientBSN { get; set; }

    [ForeignKey("PatientBSN")]
    public required Patient.Patient Patient { get; set; } // Navigatieproperty naar Patient

    [Required]
    public int MedicalProfessionalBSN { get; set; }

    [ForeignKey("MedicalProfessionalBSN")]
    public required MedicalProfessional.MedicalProfessional MedicalProfessional { get; set; } // Navigatieproperty naar MedicalProfessional

    [Required]
    public DateTime DateSend { get; set; }

    [Required]
    public required string MessageContent { get; set; }

    [Required]
    public int ReplyStatus { get; set; }
}
