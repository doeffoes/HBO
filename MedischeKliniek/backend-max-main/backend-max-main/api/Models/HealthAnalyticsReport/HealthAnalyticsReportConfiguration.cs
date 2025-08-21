using System;
using Lionsgate_setup.src.model.HealthData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.HealthAnalyticsReport;

public class HealthAnalyticsReportConfiguration : IEntityTypeConfiguration<model.HealthData.HealthAnalyticsReport>
{
    public void Configure(EntityTypeBuilder<model.HealthData.HealthAnalyticsReport> builder)
    {       
        builder.ToTable("health_analytics_report");
        // Foreign key configuratie voor Patient
        builder.HasOne(h => h.Patient)
            .WithMany()  // Zonder collectie in de Patient klasse
            .HasForeignKey(h => h.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete bij verwijdering van een Patient
    }
}
