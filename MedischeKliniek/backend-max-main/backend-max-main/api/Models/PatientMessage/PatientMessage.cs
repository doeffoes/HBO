using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.PatientMessage;

public class PatientMessage
{
    [Key]
        public int MessageId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; } // Navigatieproperty naar Patient

        [Required]
        public int MedicalProfessionalBSN { get; set; }

        [ForeignKey("MedicalProfessionalBSN")]
        public required MedicalProfessional MedicalProfessional { get; set; } // Navigatieproperty naar MedicalProfessional

        [Required]
        public DateTime DateSend { get; set; }

        [Required]
        public required string MessageContent { get; set; }

        [Required]
        public int ReplyStatus { get; set; } // Mogelijk een enum voor de reply-status
}
