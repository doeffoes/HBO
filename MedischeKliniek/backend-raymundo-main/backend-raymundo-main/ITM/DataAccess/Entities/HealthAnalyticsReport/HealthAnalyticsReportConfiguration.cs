using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.HealthAnalyticsReport;

public class HealthAnalyticsReportConfiguration : IEntityTypeConfiguration<HealthAnalyticsReport>
{
    public void Configure(EntityTypeBuilder<HealthAnalyticsReport> builder)
    {
        builder.ToTable("health_analytics_report");
        // Foreign key configuratie voor Patient
        builder.HasOne(h => h.Patient)
            .WithMany()
            .HasForeignKey(h => h.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);  // Cascade delete bij verwijdering van een Patient
    }
}
