using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Core.Abstractions;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Newtonsoft;

namespace IERP.Common.Libraries.Redis
{
    public static class RedisStartup
    {
        private const int DEFAULT_MIN_WORKER_THREADS = 100;

        private const int DEFAULT_MIN_IO_THREADS = 100;

        public static IServiceCollection AddCachesMemoryOrRedis(this IServiceCollection services, string sectionName = "Redis")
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
            services.AddSingleton<IRedisConnectionPoolManager, RedisConnectionPoolManager>();
            services.AddSingleton<ISerializer, NewtonsoftSerializer>();
            services.AddStackExchangeRedisExtensions<NewtonsoftSerializer>(redisConfiguration);
            return services;
        }

        public static void SetMinThreads()
        {
            int defaultMinWorkerThreads = DEFAULT_MIN_WORKER_THREADS;
            int defaultMinIoThreads = DEFAULT_MIN_IO_THREADS;

            string workerThreads = Environment.GetEnvironmentVariable("DefaultMinWorkerThreads");
            string iocpThreads = Environment.GetEnvironmentVariable("DefaultMinIoThreads");

            if (!string.IsNullOrEmpty(workerThreads))
            {
                int.TryParse(workerThreads, out defaultMinWorkerThreads);
            }

            if (!string.IsNullOrEmpty(iocpThreads))
            {
                int.TryParse(iocpThreads, out defaultMinIoThreads);
            }

            ThreadPool.SetMinThreads(defaultMinWorkerThreads, defaultMinIoThreads);
        }
    }
}
