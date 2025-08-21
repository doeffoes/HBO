using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.MedicalProfessionalClinic;

public class MedicalProfessionalClinicConfiguration : IEntityTypeConfiguration<model.MedicalProfessionalClinic.MedicalProfessionalClinic>
{
    public void Configure(EntityTypeBuilder<model.MedicalProfessionalClinic.MedicalProfessionalClinic> builder)
    {   
        builder.ToTable("medical_professional_clinic");
        // Samengestelde primaire sleutel configuratie
        builder.HasKey(mp => new { mp.MedicalProfessionalBSN, mp.ClinicId });

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(mp => mp.MedicalProfessional)
            .WithMany() // Er is geen collectie in MedicalProfessional
            .HasForeignKey(mp => mp.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete

        // Foreign key configuratie voor Clinic
        builder.HasOne(mp => mp.Clinic)
            .WithMany() // Er is geen collectie in Clinic
            .HasForeignKey(mp => mp.ClinicId)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete
    }
}
