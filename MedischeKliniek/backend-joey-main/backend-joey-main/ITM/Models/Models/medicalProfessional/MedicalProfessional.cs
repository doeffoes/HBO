using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.User;

namespace Lionsgate_setup.src.model.MedicalProfessionals
{
    public class MedicalProfessional
    {
        [Key]
        [Range(100000000, 999999999)]
        public required int BSN { get; set; } // Primaire sleutel

        [Key, ForeignKey("BSN")]
        public required AppUser User { get; set; } // Primaire sleutel
        public int BIGNumber { get; set; }

        public int YearsOfExperience { get; set; }

        public required string DegreesAndCertifications { get; set; }

        public DateTime LicenseExpiryDate { get; set; }

        public required string LanguagesSpoken { get; set; }

        public string? WorkSchedule { get; set; }

        public decimal ConsultationFee { get; set; }

        public AvailabilityStatus AvailabilityStatus { get; set; }

        public required string ContactEmail { get; set; }

        public required string OfficePhone { get; set; }

        public required string ClinicAddress { get; set; }

        public decimal ReviewRating { get; set; }

        public required string Specialties { get; set; }

        public int AffiliatedClinics { get; set; }
    }

    public enum AvailabilityStatus
    {
        Available = 0,
        Busy = 1,
        OnLeave = 2
    }
}

