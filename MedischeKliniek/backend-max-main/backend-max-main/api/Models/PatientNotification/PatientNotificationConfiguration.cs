using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.PatientNotification;

public class PatientNotificationConfiguration : IEntityTypeConfiguration<model.PatientNotification.PatientNotification>
{
    public void Configure(EntityTypeBuilder<model.PatientNotification.PatientNotification> builder)
    {
        builder.ToTable("patient_notification");
        builder.HasOne(pn => pn.Patient)
                .WithMany()  // Zonder collectie in de Patient klasse
                .HasForeignKey(pn => pn.PatientBSN)
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete voor notificaties wanneer patiënt wordt verwijderd
    }
}
