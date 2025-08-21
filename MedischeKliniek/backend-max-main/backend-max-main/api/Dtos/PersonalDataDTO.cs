using System.ComponentModel.DataAnnotations;

namespace api.Dtos
{
    public class PersonalDataDTO
    {
        [Required(ErrorMessage = "Personal name is required.")]
        [StringLength(100, ErrorMessage = "Personal name cannot be longer than 100 characters.")]
        public string PersonalName { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
        public string Age { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot be longer than 50 characters.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "BSN is required.")]
        [StringLength(9, ErrorMessage = "BSN must be 9 characters long.")]
        public string BSN { get; set; }

        [Required(ErrorMessage = "Date updated is required.")]
        public string DateUpdated { get; set; }

        [Required(ErrorMessage = "Emergency contact name is required.")]
        [StringLength(100, ErrorMessage = "Emergency contact name cannot be longer than 100 characters.")]
        public string EmergencyContactName { get; set; }

        [Required(ErrorMessage = "Emergency contact phone is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string EmergencyContactPhone { get; set; }

        [Required(ErrorMessage = "Primary doctor email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string PrimaryDoctorEmail { get; set; }

        [Required(ErrorMessage = "Primary doctor phone is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PrimaryDoctorPhone { get; set; }
    }
}