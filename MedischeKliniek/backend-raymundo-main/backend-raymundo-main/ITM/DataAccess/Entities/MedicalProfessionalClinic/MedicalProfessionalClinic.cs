using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.MedicalProfessionalClinic;

public class MedicalProfessionalClinic
{
        [Key]
        [Column(Order = 0)]
        public int MedicalProfessionalBSN { get; set; }

        [Key]
        [Column(Order = 1)]
        public int ClinicId { get; set; }

        public required MedicalProfessional.MedicalProfessional MedicalProfessional { get; set; } // Navigatieproperty naar MedicalProfessional

        public required Clinic.Clinic Clinic { get; set; } // Navigatieproperty naar Clinic
}
