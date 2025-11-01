using GredProject.DataAccess.UnitOfWorkImplement;
using GredProject.Services.EmailService;
using GredProject.Services.IServices;
using GredProject.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GredProject.Services
{
    public static class ServicesRegistartion
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
           
            services.AddScoped<IServiceManager, ServiceManager>();

            services.AddScoped<IAuthServices, AuthServices>();
            services.AddScoped<Func<IAuthServices>>(provider => () 
            => provider.GetRequiredService<IAuthServices>());

            
            
            services.AddTransient<IMailService, MailService>();
            return services;
        }
    }
}
