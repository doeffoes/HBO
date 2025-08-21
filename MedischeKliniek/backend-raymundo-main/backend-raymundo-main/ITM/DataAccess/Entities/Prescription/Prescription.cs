using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.Prescription;

public class Prescription
{
        [Key]
        public int PrescriptionId { get; set; }

        [Required]
        public int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient.Patient Patient { get; set; }

        [Required]
        public int MedicalProfessionalBSN { get; set; }

        [ForeignKey("MedicalProfessionalBSN")]
        public required MedicalProfessional.MedicalProfessional MedicalProfessional { get; set; }

        [Required]
        public int MedicationId { get; set; }

        [ForeignKey("MedicationId")]
        public required Medication.Medication Medication { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Frequency { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Duration { get; set; }

        [Required]
        public DateTime DateOfIssue { get; set; }

        public string? PharmacyInformation { get; set; }

        public DateTime? StartTraject { get; set; }

        public DateTime? EndTraject { get; set; }
}
