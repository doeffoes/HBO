using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.DentalProcedure;

public class DentalProcedureConfiguration : IEntityTypeConfiguration<DentalProcedure>
{
    public void Configure(EntityTypeBuilder<DentalProcedure> builder)
    {
        builder.ToTable("dental_procedure");
        // Foreign key configuratie voor Patient
        builder.HasOne(dp => dp.Patient)
            .WithMany()
            .HasForeignKey(dp => dp.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor Patient

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(dp => dp.MedicalProfessional)
            .WithMany()
            .HasForeignKey(dp => dp.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional

        // Configuratie voor decimal eigenschappen
        builder.Property(p => p.Cost)
            .HasColumnType("decimal(9,2)");
    }
}
