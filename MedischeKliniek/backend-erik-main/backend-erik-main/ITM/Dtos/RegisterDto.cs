using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.User;
using Newtonsoft.Json;

namespace ITM.Dtos
{
    public class RegisterDto
    {
        [Required]
        [Range(100000000, 999999999, ErrorMessage = "BSN must be 9 digits")]
        public int BSN { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 255 characters")]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 255 characters")]
        public string? LastName { get; set; }

        [Required]
        [StringLength(16, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 16 characters")]
        public string? UserName { get; set; }

        [Required]
        public string ProfilePicture { get; set; } = "default.jpg";

        [Required]
        [Range(600000000, 699999999, ErrorMessage = "Phone number must be a valid Dutch mobile number")]
        public int PhoneNumber { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "Street name cannot exceed 255 characters")]
        public string? StreetName { get; set; }

        [Required]
        [StringLength(10, ErrorMessage = "Address number cannot exceed 10 characters")]
        public string? AddressNumber { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number and one special character")]
        public string? Password { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "City name cannot exceed 255 characters")]
        public string? City { get; set; }

        [Required]
        [RegularExpression(@"^\d{4}[A-Z]{2}$", ErrorMessage = "Invalid postal code format")]
        public string? PostalCode { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "Country name cannot exceed 255 characters")]
        public string? CountryOfResidence { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "Insurance policy cannot exceed 255 characters")]
        public string? InsurancePolicy { get; set; }

        [Required]
        [EnumDataType(typeof(UserType), ErrorMessage = "Invalid user type")]
        public UserType UserType { get; set; }
    }
}