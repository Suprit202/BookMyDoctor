using BookMyDoctor.Utility.Logger;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookMyDoctor.Utility.Logger
{
    public static class LoggingConfiguration
    {
        public static IServiceCollection AddUtilityLayer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var logFilePath = configuration["AppSettings:LogFilePath"];
            ErrorLogger.Initialize(logFilePath!);

            return services;
        }
    }
}