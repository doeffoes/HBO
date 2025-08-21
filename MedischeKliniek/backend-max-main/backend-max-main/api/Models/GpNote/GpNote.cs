using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.GpNote;

public class GpNote
{
        [Key]
        public int NoteId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; }  // Navigatie naar Patient

        [Required]
        public int GeneralPractitionerBSN { get; set; }

        [ForeignKey("GeneralPractitionerBSN")]
        public required MedicalProfessional MedicalProfessional { get; set; }  // Navigatie naar MedicalProfessional

        [Required]
        public DateTime DateOfNote { get; set; }

        [Required]
        public required string ObservationOrComment { get; set; }

        public string? NextStepOrPlan { get; set; }
}
