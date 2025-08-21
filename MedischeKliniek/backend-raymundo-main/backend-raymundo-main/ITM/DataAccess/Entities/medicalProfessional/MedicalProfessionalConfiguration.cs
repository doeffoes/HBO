using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.MedicalProfessional;

public class MedicalProfessionalConfiguration : IEntityTypeConfiguration<MedicalProfessional>
{
       public void Configure(EntityTypeBuilder<MedicalProfessional> builder)
       {
              builder.ToTable("medical_professional");
              // Fluent API configuratie voor MedicalProfessional
              builder.HasKey(mp => mp.BSN);

              builder.HasOne(mp => mp.User)
                     .WithOne()
                     .HasForeignKey<MedicalProfessional>(mp => mp.BSN);

              // Configuratie voor decimal eigenschappen
              builder.Property(p => p.ReviewRating)
                     .HasColumnType("decimal(3,2)");


              // Configuratie voor decimal eigenschappen
              builder.Property(p => p.ConsultationFee)
                     .HasColumnType("decimal(8,2)");

              builder.ToTable(t => t.HasCheckConstraint("CK_MedicalProfessional_AvailabilityStatus", "AvailabilityStatus IN ('Available', 'Busy', 'OnLeave')"));
       }
}
