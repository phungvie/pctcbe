using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IERP.Common.Libraries.Redis;

namespace IERP.Application.Infrastructure
{
    public class ApplicationServicesInstaller
    {
        public static void ConfigureApplicationServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddCachesMemoryOrRedis();
            services.ConfigureSettings(configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>()
                    .AddSingleton(x => x.GetRequiredService<IUrlHelperFactory>()
                                        .GetUrlHelper(x.GetRequiredService<IActionContextAccessor>().ActionContext));

            services.AddDataProtection();

            services.RegisterMapperProfile();
            //services.RegisterRedisCache();
        }
    }
}
