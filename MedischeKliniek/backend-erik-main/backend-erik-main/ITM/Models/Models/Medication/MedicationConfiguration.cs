using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Medication;

public class MedicationConfiguration : IEntityTypeConfiguration<model.Medication>
{
    public void Configure(EntityTypeBuilder<model.Medication> builder)
    {
        // Map de tabel
        builder.ToTable("medication"); // Specificeert de naam van de tabel in de database

        // Configuratie van de primaire sleutel
        builder.HasKey(m => m.MedicationId);

        // Configuratie van de eigenschappen
        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.ScientificName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.Type)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.Brand)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.Dosage)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.Amount)
            .IsRequired();
    }
}
