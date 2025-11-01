using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GredProject.Services.DTOs.AuthDTOs
{
    public class RestPasswordDto
    {
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        public string Token { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "New password is required")]
        public string NewPassword { get; set; } 
    }
}
