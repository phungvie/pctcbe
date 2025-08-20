using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IERP.Application.Infrastructure.Filters;
using IERP.Common.Runtime;

namespace IERP.Application.Infrastructure
{
    public class CoreServicesInstaller
    {
        public static void ConfigureCoreServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddMvc(
                  options =>
                  {
                      options.Filters.Add(typeof(HttpGlobalExceptionFilter));
                  }
              );

            services.ConfigureSettings(configuration);

            var appSettings = configuration.GetSection(nameof(AppSettings));
            var tempFolderName = appSettings[nameof(AppSettings.TempFolderName)];
            string tempFolderPath = Path.Combine(Environment.CurrentDirectory, tempFolderName);
            if (!Directory.Exists(tempFolderPath))
                Directory.CreateDirectory(tempFolderPath);

            var templatePath = appSettings[nameof(AppSettings.TemplateFolderName)];
            if (!Directory.Exists(templatePath))
                Directory.CreateDirectory(templatePath);

            services.AddCommonCors(configuration);
            services.AddCommonFilters();
        }
    }
}
