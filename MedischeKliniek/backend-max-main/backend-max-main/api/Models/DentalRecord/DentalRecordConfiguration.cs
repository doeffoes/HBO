using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.DentalRecord;

public class DentalRecordConfiguration : IEntityTypeConfiguration<model.DentalRecord.DentalRecord>
{
    public void Configure(EntityTypeBuilder<model.DentalRecord.DentalRecord> builder)
    {
        builder.ToTable("dental_record");
        // Foreign key configuratie voor Patient
        builder.HasOne(dr => dr.Patient)
            .WithMany()  // Zonder collectie in Patient klasse
            .HasForeignKey(dr => dr.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor Patient

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(dr => dr.MedicalProfessional)
            .WithMany()  // Zonder collectie in MedicalProfessional klasse
            .HasForeignKey(dr => dr.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional
    }
}

