using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.AppLogs;

public class LogsConfiguration : IEntityTypeConfiguration<Logs>
{
    public void Configure(EntityTypeBuilder<Logs> builder)
    {

        builder.ToTable("logs");
        // Primary key configuratie
        builder.HasKey(l => l.LogId);

        // Foreign key configuratie voor User
        builder.HasOne<User.User>() // Dit is de User klasse die je zou moeten definiëren
            .WithMany() // Een User kan meerdere logs hebben
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete indien nodig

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
