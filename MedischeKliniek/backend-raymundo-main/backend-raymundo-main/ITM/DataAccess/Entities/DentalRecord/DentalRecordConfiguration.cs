using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.DentalRecord;

public class DentalRecordConfiguration : IEntityTypeConfiguration<DentalRecord>
{
    public void Configure(EntityTypeBuilder<DentalRecord> builder)
    {
        builder.ToTable("dental_record");
        // Foreign key configuratie voor Patient
        builder.HasOne(dr => dr.Patient)
            .WithMany()
            .HasForeignKey(dr => dr.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor Patient

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(dr => dr.MedicalProfessional)
            .WithMany()
            .HasForeignKey(dr => dr.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Restrict);  // Geen cascade delete voor MedicalProfessional
    }
}

