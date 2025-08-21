using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.PatientNotification;

public class PatientNotification
{
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient.Patient Patient { get; set; } // Navigatieproperty naar Patient

        [Required]
        public DateTime DateOfNotification { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Type { get; set; }

        [Required]
        public required string Message { get; set; }
}
