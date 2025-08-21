using System;
using Lionsgate_setup.src.model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Logs;

public class LogsConfiguration : IEntityTypeConfiguration<model.Logs.Logs>
{
    public void Configure(EntityTypeBuilder<model.Logs.Logs> builder)
    {

        builder.ToTable("logs");
        // Primary key configuratie
            builder.HasKey(l => l.LogId);

            // Foreign key configuratie voor User
            builder.HasOne<AppUser>() // Dit is de User klasse die je zou moeten definiëren
                .WithMany() // Een User kan meerdere logs hebben
                .HasForeignKey(l => l.BSN)
                .OnDelete(DeleteBehavior.NoAction); // Cascade delete indien nodig

            // Configuratie voor LogContent
            builder.Property(l => l.LogContent)
                .IsRequired()
                .HasColumnType("TEXT"); // TEXT type in de database

            // Configuratie voor Timestamp
            builder.Property(l => l.Timestamp)
                .IsRequired()
                .HasColumnType("DATETIME"); // DATETIME type in de database
    }
}
