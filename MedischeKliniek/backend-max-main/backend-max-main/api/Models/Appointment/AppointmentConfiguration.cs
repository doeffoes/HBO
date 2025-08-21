using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Lionsgate_setup.src.Models.Appointment;

public class AppointmentConfiguration : IEntityTypeConfiguration<model.Appointment.Appointment>
{
    public void Configure(EntityTypeBuilder<model.Appointment.Appointment> builder)
    {
        builder.ToTable("appointment");
        // Foreign key configureren voor Patient met cascade delete
        builder.HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientBSN)
            .OnDelete(DeleteBehavior.ClientCascade); // Cascade delete

        // Foreign key configureren voor MedicalProfessional met cascade delete
        builder.HasOne(a => a.MedicalProfessional)
            .WithMany()
            .HasForeignKey(a => a.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.ClientCascade); // Cascade delete

        // Check constraint voor Status
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Appointment_Status", "Status IN ('Scheduled', 'Completed', 'Canceled')");
        });
    }
}
