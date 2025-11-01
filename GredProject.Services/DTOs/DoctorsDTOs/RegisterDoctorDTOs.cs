using System;
using System.ComponentModel.DataAnnotations;

namespace GredProject.Services.DTOs.DoctorsDTOs
{
    public class RegisterDoctorDTOs
    {
        [Required(ErrorMessage = "Full name is required.")]
        [MaxLength(50, ErrorMessage = "Full name cannot exceed 50 characters.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [MaxLength(30, ErrorMessage = "Username cannot exceed 30 characters.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }

        public string? Address { get; set; }

        [Required(ErrorMessage = "Medical License is required.")]
        public string MedicalLicense { get; set; }

        [Required(ErrorMessage = "National ID is required.")]
        public string NationalId { get; set; }


        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
    }
}
