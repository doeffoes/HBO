using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.PatientNotification;

public class PatientNotificationConfiguration : IEntityTypeConfiguration<PatientNotification>
{
    public void Configure(EntityTypeBuilder<PatientNotification> builder)
    {
        builder.ToTable("patient_notification");
        builder.HasOne(pn => pn.Patient)
                .WithMany()  // Zonder collectie in de Patient klasse
                .HasForeignKey(pn => pn.PatientBSN)
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor notificaties wanneer patiënt wordt verwijderd
    }
}
