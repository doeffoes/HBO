using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.Appointment
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");

            builder.HasKey(a => a.AppointmentId);

            builder.Property(a => a.AppointmentId)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.AppointmentDateAndTime)
                .IsRequired();

            builder.Property(a => a.ClinicLocation)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.ReasonForVisit)
                .IsRequired();

            builder.Property(a => a.Status)
                .IsRequired();

            builder.HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientBSN)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.MedicalProfessional)
                .WithMany()
                .HasForeignKey(a => a.MedicalProfessionalBSN)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}