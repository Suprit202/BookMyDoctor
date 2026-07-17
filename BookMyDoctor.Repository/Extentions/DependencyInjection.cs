using BookMyDoctor.Repositories.Repository;
using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories;
using BookMyDoctor.Repository.Repositories.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookMyDoctor.Repository.Extentions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositoryLayer(this IServiceCollection services, IConfiguration configuration)
        {
            var connection = configuration.GetConnectionString("DBConnection");
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connection, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null
                    );
                })
            );

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IInitializationRepository, InitializationRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}
