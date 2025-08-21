using System;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.medicalProfessionals;

public class MedicalProfessionalConfiguration : IEntityTypeConfiguration<MedicalProfessional>
{
       public void Configure(EntityTypeBuilder<MedicalProfessional> builder)
       {      
              builder.ToTable("medical_professional");
              // Fluent API configuratie voor MedicalProfessional
              builder.HasKey(mp => mp.BSN);

              builder.HasOne(mp => mp.User)
                     .WithOne()
                     .HasForeignKey<MedicalProfessional>(mp => mp.BSN)
                     .OnDelete(DeleteBehavior.Cascade);
              
              // Configuratie voor decimal eigenschappen
              builder.Property(p => p.ReviewRating)
                     .HasColumnType("decimal(3,2)");


              // Configuratie voor decimal eigenschappen
              builder.Property(p => p.ConsultationFee)
                     .HasColumnType("decimal(8,2)");

              builder.ToTable(t => t.HasCheckConstraint("CK_MedicalProfessional_AvailabilityStatus", "AvailabilityStatus IN (0, 1, 2)"));
       }
}
