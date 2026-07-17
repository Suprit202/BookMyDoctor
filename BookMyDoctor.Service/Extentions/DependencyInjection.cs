using System;
using System.Collections.Generic;
using System.Text;
using BookMyDoctor.Service.Services;
using BookMyDoctor.Service.Services.IServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BookMyDoctor.Repository.Extentions;

namespace BookMyDoctor.Service.Extentions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServiceLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRepositoryLayer(configuration);

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IInitializationService, InitializationService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IAppointmentService, AppointmentService>();

            return services;
        }
    }
}
