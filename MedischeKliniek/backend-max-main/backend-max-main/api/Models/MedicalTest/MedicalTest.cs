using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.MedicalTest;

public class MedicalTest
{
        [Key]
        public int TestId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; }  // Navigatieproperty naar Patient

        [Required]
        public required int MedicalProfessionalBSN { get; set; }

        [ForeignKey("MedicalProfessionalBSN")]
        public required MedicalProfessional MedicalProfessional { get; set; }  // Navigatieproperty naar MedicalProfessional

        [Required]
        [MaxLength(255)]
        public required string TestName { get; set; }

        [Required]
        public DateTime DateOfTest { get; set; }

        public string? Results { get; set; } // Kan null zijn

        public DateTime? DateOfResults { get; set; } // Kan null zijn

        [Required]
        public required string LabInformation { get; set; }
}
