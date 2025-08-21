using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.DentalProcedure;

public class DentalProcedure
{
    [Key]
    public int ProcedureId { get; set; }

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
    public required string ProcedureName { get; set; }

    [Required]
    public DateTime DateOfProcedure { get; set; }

    [Required]
    public decimal Cost { get; set; }

    [MaxLength(255)]
    public string? MaterialsUsed { get; set; }

    [MaxLength(255)]
    public string? AnesthesiaUsed { get; set; }
}
