using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DataAccess.Entities.MedicalRecord;
public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.ToTable("medical_record");
        // Foreign key configureren voor Patient met cascade delete
        builder.HasOne(mr => mr.Patient)
            .WithMany()
            .HasForeignKey(mr => mr.PatientBSN)
            .OnDelete(DeleteBehavior.NoAction); // Cascade delete

        // Foreign key configureren voor MedicalProfessional met cascade delete
        builder.HasOne(mr => mr.MedicalProfessional)
            .WithMany()
            .HasForeignKey(mr => mr.MedicalProfessionalBSN)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete
    }
}
