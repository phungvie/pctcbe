using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Services.Validations;

namespace IERP.Application.Services
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection RegisterValidators(this IServiceCollection services)
        {

            services.AddScoped<IValidator<LoginRequestDto>, LoginRequestDtoValidator>();
            services.AddScoped<IValidator<CompanyCreateDto>, CompanyCreateDtoValidator>();
            services.AddScoped<IValidator<CompanyUpdateDto>, CompanyUpdateDtoValidator>();
            services.AddScoped<IValidator<CFCodeCreateDto>, CFCodeCreateDtoValidator>();
            services.AddScoped<IValidator<CFCodeUpdateDto>, CFCodeUpdateDtoValidator>();
            return services;
        }
    }
}
