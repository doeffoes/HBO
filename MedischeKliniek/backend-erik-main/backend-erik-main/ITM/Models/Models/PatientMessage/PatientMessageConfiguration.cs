using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.PatientMessage;

public class PatientMessageConfiguration : IEntityTypeConfiguration<model.PatientMessage.PatientMessage>
{
    public void Configure(EntityTypeBuilder<model.PatientMessage.PatientMessage> builder)
    {
        builder.ToTable("patient_message");
        builder.HasOne(pm => pm.Patient)
            .WithMany()  // Als je geen collectie hebt in de Patient class
            .HasForeignKey(pn => pn.PatientBSN)
            .OnDelete(DeleteBehavior.NoAction); // Verwijdert notificaties bij verwijdering van de patiënt

        // Foreign key configuratie voor MedicalProfessional
        builder.HasOne(pm => pm.MedicalProfessional)
                .WithMany()  // Zonder collectie in de MedicalProfessional klasse
                .HasForeignKey(pm => pm.MedicalProfessionalBSN)
                .OnDelete(DeleteBehavior.NoAction);  // Geen cascade delete, maar restricti
    }
}
