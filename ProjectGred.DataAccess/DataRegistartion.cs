using GredProject.DataAccess.UnitOfWorkImplement;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LungCare.Data
{
    public static class DataRegistartion
    {
        public static IServiceCollection AddDataServices(this IServiceCollection services)
        {
            // Add your data access services here
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
