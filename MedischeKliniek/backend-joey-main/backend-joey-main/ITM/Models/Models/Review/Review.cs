using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.Review
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReviewId { get; set; }

        [Required]
        [MaxLength(100)]
        public string? FirstName { get; set; } // Firstname entered by patient

        [Required]
        [MaxLength(100)]
        public string? LastName { get; set; } // Lastname entered by patient

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } // Rating (1 to 5)

        [Required]
        [Range(100000000, 999999999)]
        public int PatientBSN { get; set; } // BSN of the patient

        [Required]
        [Range(100000000, 999999999)]
        public int MedicalProfessionalBSN { get; set; } // BSN of the Medical Professional (Doctor)

        [Required]
        [MaxLength(255)]
        public string? Message { get; set; } // Message entered by the patient about the experience

        [Required]
        public DateTime DateOfReview { get; set; } = DateTime.Now;
    }
}
