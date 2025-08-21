using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.DentalRecord;

public class DentalRecord
{
    [Key]
        public int RecordId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; }  // Navigatieproperty naar Patient

        [Required]
        public int MedicalProfessionalBSN { get; set; }

        [ForeignKey("MedicalProfessionalBSN")]
        public required MedicalProfessional MedicalProfessional { get; set; }  // Navigatieproperty naar MedicalProfessional

        [Required]
        public DateTime DateOfRecord { get; set; }

        [Required]
        public required string DentalDiagnosis { get; set; }

        public string? TreatmentProvided { get; set; }

        [Required]
        public int TeethCleaned { get; set; }

        public string? XRayResults { get; set; }

        public DateTime? NextDentalAppointment { get; set; }
}
