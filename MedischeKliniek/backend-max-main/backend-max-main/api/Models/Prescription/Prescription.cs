using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.Prescription;

public class Prescription
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrescriptionId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; }

        [Required]
        public required int MedicalProfessionalBSN { get; set; }

        [ForeignKey("MedicalProfessionalBSN")]
        public required MedicalProfessional MedicalProfessional { get; set; }

        [Required]
        public int MedicationId { get; set; }

        [ForeignKey("MedicationId")]
        public required Medication Medication { get; set; }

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
