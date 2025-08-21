using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.User;
using Newtonsoft.Json;

namespace api.Dtos
{
    public class RegisterDto
    {
        [Required]
        public int BSN { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string UserName { get; set; }
        public string ProfilePicture { get; set; }
        [Required]
        public int PhoneNumber { get; set; }
        [Required]
        public string StreetName { get; set; }
        [Required]
        public string AddressNumber { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string PostalCode { get; set; }
        [Required]
        public string CountryOfResidence { get; set; }
        [Required]
        public string InsurancePolicy { get; set; }
        [Required]
        public UserType UserType { get; set; }

    }
}
