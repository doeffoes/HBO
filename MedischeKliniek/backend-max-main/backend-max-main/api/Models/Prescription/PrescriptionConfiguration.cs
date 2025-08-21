using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Prescription;

public class PrescriptionConfiguration : IEntityTypeConfiguration<model.Prescription.Prescription>
{
    public void Configure(EntityTypeBuilder<model.Prescription.Prescription> builder)
    {
        builder.ToTable("prescription");
       // Primary Key
            builder.HasKey(p => p.PrescriptionId);

            // Foreign Key for Patient
            builder.HasOne(p => p.Patient)
                .WithMany() // Assuming one Patient can have many Prescriptions
                .HasForeignKey(p => p.PatientBSN)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key for Medical Professional
            builder.HasOne(p => p.MedicalProfessional)
                .WithMany() // Assuming one Medical Professional can write many Prescriptions
                .HasForeignKey(p => p.MedicalProfessionalBSN)
                .OnDelete(DeleteBehavior.NoAction);

            // Foreign Key for Medication
            builder.HasOne(p => p.Medication)
                .WithMany() // Assuming one Medication can be prescribed in many Prescriptions
                .HasForeignKey(p => p.MedicationId)
                .OnDelete(DeleteBehavior.Cascade);
    }
}
