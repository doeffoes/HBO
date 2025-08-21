using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.MedicalProfessionalClinic;

public class MedicalProfessionalClinicConfiguration : IEntityTypeConfiguration<MedicalProfessionalClinic>
{
    public void Configure(EntityTypeBuilder<MedicalProfessionalClinic> builder)
    {
        builder.ToTable("medical_professional_clinic");
        // Samengestelde primaire sleutel configuratie
        builder.HasKey(mp => new { mp.MedicalProfessionalBSN, mp.ClinicId });

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(mp => mp.MedicalProfessional)
            .WithMany()
            .HasForeignKey(mp => mp.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete

        // Foreign key configuratie voor Clinic
        builder.HasOne(mp => mp.Clinic)
            .WithMany()
            .HasForeignKey(mp => mp.ClinicId)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete
    }
}
