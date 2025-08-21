using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.HealthData;

public class HealthDataConfiguration : IEntityTypeConfiguration<HealthData>
{
    public void Configure(EntityTypeBuilder<HealthData> builder)
    {
        builder.ToTable("health_data");
        builder.HasOne(hd => hd.Patient)
                .WithMany()
                .HasForeignKey(hd => hd.PatientBSN)
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete als Patient wordt verwijderd
        // Configuratie voor decimal eigenschappen
        builder.Property(p => p.BMI)
            .HasColumnType("decimal(5,2)");
    }
}
