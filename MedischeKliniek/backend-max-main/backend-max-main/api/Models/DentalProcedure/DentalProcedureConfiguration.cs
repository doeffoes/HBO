using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.DentalProcedure;

public class DentalProcedureConfiguration : IEntityTypeConfiguration<model.DentalRecord.DentalProcedure>
{
    public void Configure(EntityTypeBuilder<model.DentalRecord.DentalProcedure> builder)
    {   
        builder.ToTable("dental_procedure");
        // Foreign key configuratie voor Patient
        builder.HasOne(dp => dp.Patient)
            .WithMany()  // Zonder collectie in Patient klasse
            .HasForeignKey(dp => dp.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor Patient

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(dp => dp.MedicalProfessional)
            .WithMany()  // Zonder collectie in MedicalProfessional klasse
            .HasForeignKey(dp => dp.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional

        // Configuratie voor decimal eigenschappen
        builder.Property(p => p.Cost)
            .HasColumnType("decimal(9,2)");
    }
}
