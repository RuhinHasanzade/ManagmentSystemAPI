using ManagmentSystem.Business.Services.Abstracttions;
using ManagmentSystem.Business.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.ServiceRegistration
{
    public static class BusinessServiceRegistration
    {
        public static void AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<ICloudinaryService, CloudinaryService>();
            services.AddAutoMapper(_ => { } , typeof(BusinessServiceRegistration).Assembly);
        }
    }
}
