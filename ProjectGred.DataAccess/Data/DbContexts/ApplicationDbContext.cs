using Domain.Models.DoctorModuls;
using LungCare.Data.Data.Models.DoctorModuls;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GredProject.DataAccess.Data.DbContexts
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        }

        #region Tables in Database
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<PendingDoctor> PendingDoctors { get; set; }
        #endregion
    }
}
