using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Prescription;

public class ReviewConfiguration : IEntityTypeConfiguration<model.Review.Review>
{
    public void Configure(EntityTypeBuilder<model.Review.Review> builder)
    {
        // Set table name
        builder.ToTable("review");

        // Configure the primary key and auto-increment
        builder.HasKey(r => r.ReviewId);
        builder.Property(r => r.ReviewId)
               .ValueGeneratedOnAdd() // Auto-incrementing identity column
               .IsRequired();

        // Configure other properties
        builder.Property(r => r.FirstName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(r => r.LastName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(r => r.Rating)
               .IsRequired();

        builder.Property(r => r.PatientBSN)
               .IsRequired();

        builder.Property(r => r.MedicalProfessionalBSN)
               .IsRequired();

        builder.Property(r => r.Message)
               .HasMaxLength(255)
               .IsRequired();

        builder.Property(r => r.DateOfReview)
               .IsRequired();
    }
}
