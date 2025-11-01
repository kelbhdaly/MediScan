using Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GredProject.Services.DTOs.PatientsDtos
{
    public class PatientDTO
    {

        public string UserName { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        // معلومات المريض العامة
        public string FullName { get; set; } = string.Empty;

        public int Age { get; set; }

        public Gender Gender { get; set; } // enum: Male / Female / Other

    }
}
