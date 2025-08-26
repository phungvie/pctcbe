using AspNetCoreRateLimit;
using AspNetCoreRateLimit.Redis;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Core.Abstractions;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Newtonsoft;
using System.Reflection;
using System.Text.RegularExpressions;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Infrastructure.Middlewares;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Application.Interfaces.Internal;
using IERP.Application.Services;
using IERP.Application.Services.Implementations;
using IERP.Application.Services.Implementations.Common;
using IERP.Application.Services.Implementations.FileHandlers;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.DbAudits;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Security;
using IERP.Common.Runtime.Session;
using IERP.Services.Implementations;
using IERP.Services.Implementations.Common;
using IERP.Services.Implementations.Internal;

namespace IERP.Application.Infrastructure
{
    public static class StartupApplicationExtensions
    {
        private const int DefaultMinWorkerThreads = 100;

        private const int DefaultMinIoThreads = 100;

        static readonly ILoggerFactory loggerFactory = new LoggerFactory();

        static readonly ILogger _logger = loggerFactory.CreateLogger(nameof(StartupApplicationExtensions));

        public static IServiceCollection RegisterDbContext<TDbContext>(this IServiceCollection services, string connectionString)
            where TDbContext : DbContext
        {
            var migrationsAssembly = typeof(StartupApplicationExtensions).GetTypeInfo().Assembly.GetName().Name;
            services.AddDbContext<TDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(migrationsAssembly));
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            }); ;
            return services;
        }

        public static IServiceCollection RegisterCoreServices(this IServiceCollection services)
        {
            services.AddTransient<TokenManagerMiddleware>();
            //services.AddTransient<WebSocketsMiddleware>();
            services.AddScoped<IDbAuditHelper, DbAuditHelper>();
            services.AddScoped<IApiSession, ApiSession>();
            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<ITokenManager, TokenManager>();
            services.AddScoped<IConfigTextManager, ConfigTextManager>();
            services.AddScoped<IMenoryCacheManager, MenoryCacheManager>();
            services.AddScoped<IRedisCacheProvider, RedisCacheProvider>();
            services.AddScoped<INumberingService, NumberingService>();
            services.AddScoped<IKeycloakAuthService, KeycloakAuthService>();

            services.AddScoped<IMasterDataService, MasterDataService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserGroupService, UserGroupService>();
            services.AddScoped<ITemplateUploadService, TemplateUploadService>();
            services.AddScoped<IReportPeriodService, ReportPeriodService>();
            services.AddScoped<IRatingPointService, RatingPointService>();
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IShoppingCentreService, ShoppingCentreService>();
            services.AddScoped<INpsCriteriaService, NpsCriteriaService>();
            services.AddScoped<IIndustryQuitRatioService, IndustryQuitRatioService>();
            services.AddScoped<ISurveyResultService, SurveyResultService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IDivisionService, DivisionService>();
            services.AddScoped<IMdTitleService, MdTitleService>();
            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IRoleService, RoleService>();

            services.AddScoped<IConnectionManager, ConnectionManager>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IDataPermissionService, DataPermissionService>();
            services.AddScoped<IFootfallService, FootfallService>();
            services.AddScoped<ICFCodeService, CFCodeService>();
            services.AddScoped<IDataWarehouseService, DataWarehouseService>();
            services.AddScoped<IPeriodDataSourceConfigService, PeriodResourceConfigService>();
            services.AddScoped<IConfigProcessDataService, ConfigProcessDataService>();
            services.AddScoped<IFinancialPlanService, FinancialPlanService>();
            services.AddScoped<IEstimateService, EstimateService>();
            services.AddScoped<IReportCompanyService, ReportCompanyService>();
            services.AddScoped<ICashOutflowService, CashOutflowService>();
            services.AddScoped<ITicketTypeService, TicketTypeService>();
            services.AddScoped<IRatingCoefficientService, RatingCoefficientService>();

            services.AddScoped<IFileHandlerServiceFactory, FileHandlerServiceFactory>();
            services.AddScoped<CommonXlsIOFileHandler>();
            services.AddScoped<KHTC04XlslOFileHandler>();
            services.AddScoped<KHTC05XlslOFileHandler>();
            services.AddScoped<KHTC06XlslOFileHandler>();
            services.AddScoped<KHTC07XlslOFileHandler>();
            services.AddScoped<KHTC07v2XlslOFileHandler>();
            services.AddScoped<KHTC08XlslOFileHandler>();
            services.AddScoped<KHTC09XlslOFileHandler>();
            services.AddScoped<KHTC12XlslOFileHandler>();

            //Add Use LimitRate
            services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
            services.AddInMemoryRateLimiting();
            services.RegisterValidators();
            return services;
        }

        public static IServiceCollection RegisterCoreInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var coreConnectionString = configuration.GetValue<string>("ConnectionStrings:CoreConnection")
               ?? throw new ArgumentNullException("Connection string 'CoreConnection' not found.");

            var identityConnectionString = configuration.GetValue<string>("ConnectionStrings:IdentityConnection")
                ?? throw new ArgumentNullException("Connection string 'IdentityConnection' not found.");

            var externalConnection = configuration.GetValue<string>("ConnectionStrings:ExternalConnection")
               ?? throw new ArgumentNullException("Connection string 'ExternalConnection' not found.");

            services.RegisterDbContext<AuthDbContext>(identityConnectionString);
            services.RegisterUnitOfWork<AuthDbContext>();

            services.RegisterDbContext<CoreDbContext>(coreConnectionString);
            services.RegisterUnitOfWork<CoreDbContext>();

            services.RegisterDbContext<ExternalDbContext>(externalConnection);
            services.RegisterUnitOfWork<ExternalDbContext>();

            services.RegisterCoreServices();
            return services;
        }

        public static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettings>(configuration.GetSection(nameof(AppSettings)));
            services.Configure<JwtIssuerOptions>(configuration.GetSection(nameof(JwtIssuerOptions)));
            services.Configure<LicenseConnectionKeys>(configuration.GetSection(nameof(LicenseConnectionKeys)));
            services.Configure<RedisOptions>(configuration.GetSection("Redis"));
            services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
            services.Configure<IdentityOptions>(configuration.GetSection("IdentityOptions"));
            return services;
        }

        public static IServiceCollection RegisterRedisCache(this IServiceCollection services, string sectionName = "Redis")
        {
            var configuration = services.BuildServiceProvider().GetService<IConfiguration>();
            var redisSection = configuration.GetSection(sectionName);
            if (redisSection == null)
            {
                throw new ArgumentNullException("Redis configuration should not be null.");
            }
            var redisConfiguration = redisSection.Get<RedisConfiguration>();
            services.AddSingleton(redisConfiguration);
            services.AddSingleton<IDistributedCache, RedisCache>();
            services.AddSingleton<IRedisClient, RedisClient>();
            services.AddSingleton<ISerializer, NewtonsoftSerializer>();
            services.AddRedisRateLimiting();
            return services;
        }

        public static void UseCommonCors(this IApplicationBuilder app)
        {
            _logger.LogInformation("Begin UseCommonCors");
            app.UseCors("CorsPolicy");
            _logger.LogInformation("End UseCommonCors");
        }

        public static IServiceCollection AddCommonFilters(this IServiceCollection services)
        {
            services.AddScoped<UserAcitve>();
            return services;
        }

        public static IServiceCollection AddCommonCors(this IServiceCollection services, IConfiguration configuration)
        {
            _logger.LogInformation("Begin AddCommonCors");
            var isAllowedOriginEnabled = configuration.GetValue<bool>("AllowedOrigins:Enable");
            var stringUrls = configuration.GetSection("AllowedOrigins:Urls").Get<List<string>>();
            _logger.LogInformation("isAllowedOriginEnabled {0}", isAllowedOriginEnabled);
            if (isAllowedOriginEnabled && stringUrls.Count > 0)
            {
                var corsOriginAllowed = stringUrls.ToArray();
                services.AddCors(options =>
                {
                    options.AddPolicy("CorsPolicy",
                        builder => builder.SetIsOriginAllowed((host) =>
                        {
                            var result = corsOriginAllowed.Any(origin => Regex.IsMatch(host, origin, RegexOptions.IgnoreCase));
                            return result;
                        })
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials());
                });
            }
            _logger.LogInformation("End AddCommonCors");
            return services;
        }
    }
}
