using Common.Extensions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using StackExchange.Redis;
using IERP.Application.Interfaces.Internal;
using IERP.Common.Dependency;
using IERP.Common.Runtime;

namespace IERP.Services.Implementations.Internal
{
    public class RedisCacheProvider : IRedisCacheProvider
    {
        private static readonly RedisOptions _redisOptions = SingletonDependency<IOptions<RedisOptions>>.Instance.Value;

        private readonly Lazy<IConnectionMultiplexer> _connection;

        public IConnectionMultiplexer Connection { get { return _connection.Value; } }

        public IDatabase Database => Connection.GetDatabase();

        public RedisCacheProvider()
        {

            _connection = new Lazy<IConnectionMultiplexer>(() =>
            {
                ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(_redisOptions.ConnectionString);
                return redis;
            });
        }

        public async Task SetAsync<T>(string key, T value)
        {
            if (Database.KeyExists(key))
                Database.KeyDelete(key);

            await SetAsync(key, value, new DistributedCacheEntryOptions());
        }

        public async Task SetAsync<T>(string key, T value, DistributedCacheEntryOptions options)
        {
            await Database.StringSetAsync(key, value.ToJsonString());
        }

        public async Task<bool> KeyExistsAsync(string key)
        {
            return await Database.KeyExistsAsync(key);
        }

        public async Task<T> GetByKey<T>(string key)
        {
            try
            {
                var response = Database.StringGet(key);
                return JsonConvert.DeserializeObject<T>(response.ToJsonString());
            }
            catch (Exception e)
            {
                return default(T);
            }
        }
    }
}
