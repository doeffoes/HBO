using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.Passwords;

public class PasswordsConfiguration : IEntityTypeConfiguration<Passwords>
{
    public void Configure(EntityTypeBuilder<Passwords> builder)
    {
        builder.ToTable("passwords"); // Tabelnaam configuratie
                                      // Primary key configuratie
        builder.HasKey(p => p.BSN);

        // Foreign key configuratie voor User
        builder.HasOne<User.User>() // Dit is de User klasse die je zou moeten definiëren
            .WithOne() // Veronderstelt dat elke User precies één wachtwoord heeft
            .HasForeignKey<Passwords>(p => p.BSN)
            .OnDelete(DeleteBehavior.NoAction); // Cascade delete indien nodig

        // Configuratie voor PasswordHash
        builder.Property(p => p.PasswordHash)
            .IsRequired()
            .HasMaxLength(128);

        // Configuratie voor Salt
        builder.Property(p => p.Salt)
            .IsRequired()
            .HasMaxLength(32);

        // Configuratie voor Current
        builder.Property(p => p.Current)
            .IsRequired()
            .HasDefaultValue(1); // Standaardwaarde voor current
    }
}

