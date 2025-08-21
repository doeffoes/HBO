using Lionsgate_setup.src.model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Passwords;

public class PasswordsConfiguration : IEntityTypeConfiguration<model.Passwords.Passwords>
{
    public void Configure(EntityTypeBuilder<model.Passwords.Passwords> builder)
    {   
        builder.ToTable("passwords"); // Tabelnaam configuratie
        // Primary key configuratie
            builder.HasKey(p => p.BSN);

            // Foreign key configuratie voor User
            builder.HasOne<AppUser>() // Dit is de User klasse die je zou moeten definiëren
                .WithOne() // Veronderstelt dat elke User precies één wachtwoord heeft
                .HasForeignKey<model.Passwords.Passwords>(p => p.BSN)
                .OnDelete(DeleteBehavior.NoAction); // Cascade delete indien nodig

            // Configuratie voor PasswordHash
            builder.Property(p => p.PasswordHash)
                .IsRequired()
                .HasMaxLength(128);
            
            // Configuratie voor Current
            builder.Property(p => p.Current)
                .IsRequired()
                .HasDefaultValue(1); // Standaardwaarde voor current
    }
}

