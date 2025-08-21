using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Invoice;

public class InvoiceConfiguration : IEntityTypeConfiguration<model.Invoice.Invoice>
{
    public void Configure(EntityTypeBuilder<model.Invoice.Invoice> builder)
    {       
        builder.ToTable("invoice");
        // Primary Key
        builder.HasKey(i => i.InvoiceId);

        // Foreign Key for Patient
        builder.HasOne(i => i.Patient)
            .WithMany() // Assuming one patient can have many invoices
            .HasForeignKey(i => i.PatientBSN)
            .OnDelete(DeleteBehavior.Cascade);

        // Table-specific configurations
        builder.Property(i => i.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(9, 2)"); // Ensuring the precision for TotalAmount

        // Default Value for PaymentStatus
        builder.Property(i => i.PaymentStatus)
            .HasDefaultValue(0);

        // Set MaxLength for PaymentMethod
        builder.Property(i => i.PaymentMethod)
            .HasMaxLength(255)
            .IsRequired();
    }
}
