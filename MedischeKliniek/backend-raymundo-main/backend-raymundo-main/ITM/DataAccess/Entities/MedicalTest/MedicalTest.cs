using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.MedicalTest;

public class MedicalTest
{
        [Key]
        public int TestId { get; set; }

        [Required]
        public int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient.Patient Patient { get; set; }  // Navigatieproperty naar Patient

        [Required]
        public int MedicalProfessionalBSN { get; set; }

        [ForeignKey("MedicalProfessionalBSN")]
        public required MedicalProfessional.MedicalProfessional MedicalProfessional { get; set; }  // Navigatieproperty naar MedicalProfessional

        [Required]
        [MaxLength(255)]
        public required string TestName { get; set; }

        [Required]
        public DateTime DateOfTest { get; set; }

        public string? Results { get; set; }

        public DateTime? DateOfResults { get; set; }

        [Required]
        public required string LabInformation { get; set; }
}
