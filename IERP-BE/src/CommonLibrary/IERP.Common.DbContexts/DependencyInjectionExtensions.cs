using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using IERP.Common.Constants;

namespace IERP.Common.DbContexts
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection RegisterDbContext<TDbContext>(this IServiceCollection services, [NotNull] string connectionString)
            where TDbContext : DbContext
        {
            var migrationsAssembly = typeof(DependencyInjectionExtensions).GetTypeInfo().Assembly.GetName().Name;
            services.AddDbContext<TDbContext>(options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sql => sql.MigrationsAssembly(migrationsAssembly)
                              .CommandTimeout(CommonConstants.DefaultTimeout)
                );
            });
            return services;
        }

        public static IServiceCollection RegisterAuthDbContext<TDbContext>(this IServiceCollection services, [NotNull] string connectionString)
            where TDbContext : DbContext
        {
            var migrationsAssembly = typeof(DependencyInjectionExtensions).GetTypeInfo().Assembly.GetName().Name;
            services.AddDbContext<TDbContext>(options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sql => sql.MigrationsAssembly(migrationsAssembly)
                              .CommandTimeout(CommonConstants.DefaultTimeout)
                );
                options.UseOpenIddict<Guid>();
            });
            return services;
        }
    }
}
