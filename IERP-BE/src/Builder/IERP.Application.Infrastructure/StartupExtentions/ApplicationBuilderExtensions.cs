using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using IERP.Application.Infrastructure.Middlewares;

namespace IERP.Application.Infrastructure
{
    public static class ApplicationBuilderExtensions
    {
        static readonly ILoggerFactory loggerFactory = new LoggerFactory();

        static readonly ILogger _logger = loggerFactory.CreateLogger(nameof(StartupApplicationExtensions));

        public static IApplicationBuilder UseCustomMiddleware(this IApplicationBuilder appBuilder)
        {
            _logger.LogInformation($"Begin Register Custom Middleware at {nameof(ApplicationBuilderExtensions)}");
            //appBuilder.UseMiddleware<WebSocketsMiddleware>();
            appBuilder.UseMiddleware<TokenManagerMiddleware>();
            appBuilder.UseIpRateLimiting();
            _logger.LogInformation($"Finish Register Custom Middleware at {nameof(ApplicationBuilderExtensions)}");
            return appBuilder;
        }
    }
}
