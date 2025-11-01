using Domain.Models.DoctorModuls;
using Microsoft.AspNetCore.Identity;

namespace GredProject.DataAccess.Data.DbContexts
{
    public class ApplicationUser : IdentityUser
    {
       
        public string Address { get; set; }
        public int? DoctorId { get; set; }
        public Doctor Doctor { get; set; }

    }
}
