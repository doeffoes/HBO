using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Referral;

public class ReferralConfiguration : IEntityTypeConfiguration<model.Referral.Referral>
{
    public void Configure(EntityTypeBuilder<model.Referral.Referral> builder)
    {
        builder.ToTable("referral");
        // Foreign key configuratie voor Patient
            builder.HasOne(r => r.Patient)   // Navigatie-eigenschap naar de Patient-entiteit
                   .WithMany()               // Zonder collectie in de Patient klasse
                   .HasForeignKey(r => r.PatientBSN)  // Koppel de foreign key kolom
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete

            // Foreign key configuratie voor MedicalProfessional
            builder.HasOne(r => r.MedicalProfessional)  // Navigatie-eigenschap naar de MedicalProfessional-entiteit
                   .WithMany()                          // Zonder collectie in MedicalProfessional klasse
                   .HasForeignKey(r => r.MedicalProfessionalBSN)  // Koppel de foreign key kolom
                   .OnDelete(DeleteBehavior.Restrict);   // Geen cascade delete voor professionals
    }
}

