using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.Clinic;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
                builder.ToTable("clinic");
                builder.Property(c => c.ClinicName)
                        .IsRequired()
                        .HasMaxLength(255);

                builder.Property(c => c.Address)
                        .IsRequired()
                        .HasMaxLength(255);

                builder.Property(c => c.ContactInformation)
                        .IsRequired()
                        .HasMaxLength(255);

                builder.Property(c => c.SpecialtiesOffered)
                        .IsRequired();
        }
}
