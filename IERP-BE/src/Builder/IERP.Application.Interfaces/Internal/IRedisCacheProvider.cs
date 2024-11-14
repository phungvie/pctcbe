using Microsoft.Extensions.Caching.Distributed;

namespace IERP.Application.Interfaces.Internal
{
    public interface IRedisCacheProvider
    {
        Task SetAsync<T>(string key, T value);

        Task SetAsync<T>(string key, T value, DistributedCacheEntryOptions options);

        Task<bool> KeyExistsAsync(string key);

        Task<T> GetByKey<T>(string key);
    }
}
