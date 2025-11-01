using GredProject.DataAccess.Data.DbContexts;
using GredProject.Services.IServices;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace GredProject.Services.Services
{
    public class DataSeeding : IDataSeeding
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DataSeeding(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync()
        {
            // 1. Roles
            if (!await _roleManager.RoleExistsAsync("Doctor"))
                await _roleManager.CreateAsync(new IdentityRole("Doctor"));

            if (!await _roleManager.RoleExistsAsync("Patient"))
                await _roleManager.CreateAsync(new IdentityRole("Patient"));

       

            // 2. Doctor
            var doctor = await _userManager.FindByEmailAsync("doctor@dr.22");
            if (doctor == null)
            {
                var newDoctor = new ApplicationUser
                {
                    UserName = "doctor",
                    Email = "doctor@dr.22",
                    PhoneNumber = "1234567890",
                    Address = "123 Doctor St"
                };

                var result = await _userManager.CreateAsync(newDoctor, "Doctor@123");
                if (result.Succeeded)
                    await _userManager.AddToRoleAsync(newDoctor, "Doctor");
            }
            var x= 5;
            Console.WriteLine("anyThing + ",x );

            // 3. Patient
            var patient = await _userManager.FindByEmailAsync("patient@pt.22");
            if (patient == null)
            {
                var newPatient = new ApplicationUser
                {
                    UserName = "patient",
                    Email = "patient@pt.22",
                    PhoneNumber = "0987654321",
                    Address = "456 Patient Rd"
                };

                var result = await _userManager.CreateAsync(newPatient, "Patient@123");
                if (result.Succeeded)
                    await _userManager.AddToRoleAsync(newPatient, "Patient");
            }

       
        }
    }
}
