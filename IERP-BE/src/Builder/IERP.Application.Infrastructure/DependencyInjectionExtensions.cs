using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using IERP.Application.Infrastructure.Mappers;
using IERP.Application.Infrastructure.Middlewares;

namespace IERP.Application.Infrastructure
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection RegisterMapperProfile(this IServiceCollection services)
        {
            var config = new MapperConfiguration(c =>
            {
                c.AddProfile<AppAutherMapperProfile>();
                c.AddProfile<CoreMappingProfile>();
            });
            services.AddSingleton<IMapper>(s => config.CreateMapper());
            return services;
        }

        public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services)
        {
            services.AddTransient<TokenManagerMiddleware>();
            //services.AddHostedService<Worker>();
            return services;
        }
    }
}
