using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.GpNote;

public class GpNoteConfiguration : IEntityTypeConfiguration<GpNote>
{
    public void Configure(EntityTypeBuilder<GpNote> builder)
    {
        builder.ToTable("gp_note");
        // Foreign key configuratie voor Patient
        builder.HasOne(g => g.Patient)
            .WithMany()
            .HasForeignKey(g => g.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete als de Patient wordt verwijderd

        // Foreign key configuratie voor General Practitioner (MedicalProfessional)
        builder.HasOne(g => g.MedicalProfessional)
            .WithMany()
            .HasForeignKey(g => g.GeneralPractitionerBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional
    }
}
