using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.GpNote;

public class GpNoteConfiguration : IEntityTypeConfiguration<model.GpNote.GpNote>
{
    public void Configure(EntityTypeBuilder<model.GpNote.GpNote> builder)
    {   
        builder.ToTable("gp_note");
        // Foreign key configuratie voor Patient
        builder.HasOne(g => g.Patient)
            .WithMany()  // Zonder collectie in de Patient klasse
            .HasForeignKey(g => g.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete als de Patient wordt verwijderd

        // Foreign key configuratie voor General Practitioner (MedicalProfessional)
        builder.HasOne(g => g.MedicalProfessional)
            .WithMany()  // Zonder collectie in de MedicalProfessional klasse
            .HasForeignKey(g => g.GeneralPractitionerBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional
    }
}
