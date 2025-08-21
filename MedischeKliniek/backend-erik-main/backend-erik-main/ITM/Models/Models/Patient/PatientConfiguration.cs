using System;
using Lionsgate_setup.src.model.Patients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Patients;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("patient");
        // Foreign key configureren voor User met cascade delete
        builder.HasOne(p => p.User)
            .WithOne()
            .HasForeignKey<Patient>(p => p.BSN)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete

        // Foreign key configureren voor PrimaryPhysician met cascade delete
        builder.HasOne(p => p.Physician)
            .WithMany()
            .HasForeignKey(p => p.PrimaryPhysician)
            .OnDelete(DeleteBehavior.NoAction); // Cascade delete

        // Configuratie voor decimal eigenschappen
        builder.Property(p => p.Weight)
            .HasColumnType("decimal(5,2)");

        // Check constraint voor BloodType
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Patient_BloodType", "BloodType IN (0, 1, 2, 3, 4, 5, 6, 7)");
        });
    }
}
