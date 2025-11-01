using GredProject.DataAccess.Data.DbContexts;
using GredProject.DataAccess.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.DoctorModuls
{
    public class Doctor : BaseEntity<int>
    {
        [Required(ErrorMessage ="Full Name Is Required")]
        public string FullName { get; set; }
        [Required]
        public string MedicalLicense { get; set; }

        [Required]
        public string NationalId { get; set; }

        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }

        [ForeignKey(nameof(User))]
        public string UserId { get; set; }

        public ApplicationUser User { get; set; }
    }
}
