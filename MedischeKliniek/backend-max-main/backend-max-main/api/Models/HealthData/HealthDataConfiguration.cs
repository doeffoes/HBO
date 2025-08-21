using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.HealthData;

public class HealthDataConfiguration : IEntityTypeConfiguration<model.HealthData.HealthData>
{
    public void Configure(EntityTypeBuilder<model.HealthData.HealthData> builder)
    {   
        builder.ToTable("health_data");
        builder.HasOne(hd => hd.Patient)
                .WithMany()  // Zonder collectie in de Patient klasse
                .HasForeignKey(hd => hd.PatientBSN)
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete als Patient wordt verwijderd
        // Configuratie voor decimal eigenschappen
        builder.Property(p => p.BMI)
            .HasColumnType("decimal(5,2)");
    }
}
