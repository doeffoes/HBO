using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.MedicalProfessional
{
    public class MedicalProfessional
    {
        public int BSN { get; set; } // Primaire sleutel
        public required User.User User { get; set; } // Navigatieproperty naar User
        public int BIGNumber { get; set; }
        public int YearsOfExperience { get; set; }
        public required string DegreesAndCertifications { get; set; }
        public DateTime LicenseExpiryDate { get; set; }
        public required string LanguagesSpoken { get; set; }
        public string? WorkSchedule { get; set; }
        public decimal ConsultationFee { get; set; }
        public string? AvailabilityStatus { get; set; }
        public required string ContactEmail { get; set; }
        public required string OfficePhone { get; set; }
        public required string ClinicAddress { get; set; }
        public decimal ReviewRating { get; set; }
        public required string Specialties { get; set; }
        public int AffiliatedClinics { get; set; }
    }
}

