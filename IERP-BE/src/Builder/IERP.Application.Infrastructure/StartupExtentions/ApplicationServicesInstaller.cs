using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IERP.Application.Infrastructure.Mappers;

namespace IERP.Application.Infrastructure.Extensions
{
    public class ApplicationServicesInstaller
    {
        public static void ConfigureApplicationServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services
                .AddSingleton<IActionContextAccessor, ActionContextAccessor>()
                .AddSingleton(
                    x => x
                        .GetRequiredService<IUrlHelperFactory>()
                        .GetUrlHelper(x.GetRequiredService<IActionContextAccessor>().ActionContext));

            services.AddDataProtection();
            services
                .AddSingleton<IActionContextAccessor, ActionContextAccessor>()
                .AddSingleton(
                    x => x
                        .GetRequiredService<IUrlHelperFactory>()
                        .GetUrlHelper(x.GetRequiredService<IActionContextAccessor>().ActionContext));

            services.AddAutoMapper(typeof(AppAutherMapperProfile));
            services.AddSingleton<IMapper>(sp => new Mapper(sp.GetRequiredService<AutoMapper.IConfigurationProvider>(), sp.GetService));
        }
    }
}
