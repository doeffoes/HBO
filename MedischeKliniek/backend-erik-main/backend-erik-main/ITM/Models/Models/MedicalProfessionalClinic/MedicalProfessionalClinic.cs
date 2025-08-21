using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;

namespace Lionsgate_setup.src.model.MedicalProfessionalClinic;

public class MedicalProfessionalClinic
{

    [Key]
    [Column(Order = 1)]
    public int ClinicId { get; set; }
    [Key]
    [Column(Order = 0)]
    public required int MedicalProfessionalBSN { get; set; }
    [ForeignKey("MedicalProfessionalBSN")]
    public required MedicalProfessional MedicalProfessional { get; set; } // Navigatieproperty naar MedicalProfessional

    public required Clinic.Clinic Clinic { get; set; } // Navigatieproperty naar Clinic
}
