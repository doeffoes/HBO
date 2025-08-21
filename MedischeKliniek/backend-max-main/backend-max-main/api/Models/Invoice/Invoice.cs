using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.Invoice;

public class Invoice
{
    [Key]
        public int InvoiceId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; }

        [Required]
        public DateTime DateIssued { get; set; }

        [Required]
        public required string ServicesRendered { get; set; }

        [Required]
        [Column(TypeName = "decimal(9, 2)")] // Specificatie van precisie en schaal
        public decimal TotalAmount { get; set; }

        [Required]
        public int PaymentStatus { get; set; } = 0; // Default waarde is 0

        [Required]
        [MaxLength(255)]
        public required string PaymentMethod { get; set; }
}
