using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.User;
using Newtonsoft.Json;

namespace ITM.Dtos
{
    public class ReviewDTO
    {
        [Required]
        public int PatientBSN { get; set; }

        [Required]
        public int MedicalProfessionalBSN { get; set; }

        [Required]
        [MaxLength(255)]
        public string ReferredTo { get; set; }

        [Required]
        public string ReasonForReferral { get; set; }

        [Required]
        public DateTime DateOfReferral { get; set; }

        public int ReferralStatus { get; set; } // Could be an enum, could be an integer

        // New property for the review message
        [Required]
        public string Message { get; set; }

        // Optional: Add additional properties like a rating, if applicable
        [Required]
        public int Rating { get; set; }
    }
}