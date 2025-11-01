using GredProject.DataAccess.Data.DbContexts;
using GredProject.DataAccess.UnitOfWorkImplement;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GredApp.Api
{
    public static class AddIdentityRegistration
    {
        public static IServiceCollection AddDataAccessRegister(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            return services;
        }
    }
}
