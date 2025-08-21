using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.MedicalTest;

public class MedicalTestConfiguration : IEntityTypeConfiguration<MedicalTest>
{
    public void Configure(EntityTypeBuilder<MedicalTest> builder)
    {
        builder.ToTable("medical_test");
        // Foreign key configuratie voor Patient
        builder.HasOne(mt => mt.Patient)
            .WithMany()
            .HasForeignKey(mt => mt.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor Patient

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(mt => mt.MedicalProfessional)
            .WithMany()
            .HasForeignKey(mt => mt.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional
    }
}
