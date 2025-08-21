using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;


namespace Lionsgate_setup.src.model.Appointment;

public class Appointment
{
    [Key]
    public int AppointmentId { get; set; }

    [Required]
    public required int PatientBSN { get; set; }

    [ForeignKey("PatientBSN")]
    public required Patient Patient { get; set; } // Navigatieproperty naar Patient

    [Required]
    public required int MedicalProfessionalBSN { get; set; }

    [ForeignKey("MedicalProfessionalBSN")]
    public required MedicalProfessional MedicalProfessional { get; set; } // Navigatieproperty naar MedicalProfessional

    [Required]
    public required DateTime AppointmentDateAndTime { get; set; }

    [Required]
    [MaxLength(255)]
    public required string ClinicLocation { get; set; }

    [Required]
    public required string ReasonForVisit { get; set; }

    public string? NotesOrObservations { get; set; }

    [Required]
    public required AppointmentStatus Status { get; set; } // Enum gebruikt voor Status
}

public enum AppointmentStatus
{
    Scheduled,
    Completed,
    Canceled
}
