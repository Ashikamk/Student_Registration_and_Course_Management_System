using System;
using System.ComponentModel.DataAnnotations;

namespace Scope_India_Projecct.Models.ViewRegistration
{
    public class StudentModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50, ErrorMessage = "First Name can't be longer than 50 characters.")]
        public string? FirstName { get; set; }
    
        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(50, ErrorMessage = "Last Name can't be longer than 50 characters.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(10, ErrorMessage = "Gender can't be longer than 10 characters.")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateTime? DateOfBirth { get; set; } // Changed to DateTime for broader compatibility

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid Phone Number.")]
        public string? PhoneNumber { get; set; } // Changed to string to handle phone number formatting issues

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(100, ErrorMessage = "Country name can't be longer than 100 characters.")]
        public string? Country { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [StringLength(100, ErrorMessage = "State name can't be longer than 100 characters.")]
        public string? State { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, ErrorMessage = "City name can't be longer than 100 characters.")]
        public string? City { get; set; }

        [Required(ErrorMessage = "Educational Qualification is required.")]
        [StringLength(100, ErrorMessage = "Educational Qualification can't be longer than 100 characters.")]
        public string? EducationalQualification { get; set; }
        
        [StringLength(200, ErrorMessage = "Hobbies description can't be longer than 200 characters.")]
        public string? Hobbies { get; set; }

        [Required]
        public string? Avatar { get; set; }
        // Avatar URL validation removed (assuming it's a file path, not a URL)
        //public string Avatar { get; set; }
    }
}
