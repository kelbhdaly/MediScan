using GredProject.DataAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LungCare.Data.Data.Models.DoctorModuls
{
    public class PendingDoctor : BaseEntity<int>
    {

        public string FullName { get; set; }
        public string UserId { get; set; }

        public string MedicalLicense { get; set; }
        public string NationalId { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}
