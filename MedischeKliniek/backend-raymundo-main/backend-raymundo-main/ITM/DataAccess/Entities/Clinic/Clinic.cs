using System;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Entities.Clinic;

public class Clinic
{
        [Key]
        public int ClinicId { get; set; }

        [Required]
        [MaxLength(255)]
        public required string ClinicName { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Address { get; set; }

        [Required]
        [MaxLength(255)]
        public required string ContactInformation { get; set; }

        [Required]
        public required string SpecialtiesOffered { get; set; }
}
