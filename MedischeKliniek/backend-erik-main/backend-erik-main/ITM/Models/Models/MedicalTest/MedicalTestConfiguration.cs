using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.MedicalTest;

public class MedicalTestConfiguration : IEntityTypeConfiguration<model.MedicalTest.MedicalTest>
{
    public void Configure(EntityTypeBuilder<model.MedicalTest.MedicalTest> builder)
    {
        builder.ToTable("medical_test");
        // Foreign key configuratie voor Patient
        builder.HasOne(mt => mt.Patient)
            .WithMany()  // Zonder collectie in Patient klasse
            .HasForeignKey(mt => mt.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor Patient

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(mt => mt.MedicalProfessional)
            .WithMany()  // Zonder collectie in MedicalProfessional klasse
            .HasForeignKey(mt => mt.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional
    }
}
