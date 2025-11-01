using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GredProject.Services.DTOs.AuthDTOs
{
    public class RegisterDTOs
    {
  
        public string UserName { get; set; } = default!;
        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = default!;
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; } = default!;
        [EmailAddress]
        public string Email { get; set; } = default!;
        public string Address { get; set; } = default!;
        [Phone]
        public string PhoneNumber { get; set; } = default!;

    }
}
