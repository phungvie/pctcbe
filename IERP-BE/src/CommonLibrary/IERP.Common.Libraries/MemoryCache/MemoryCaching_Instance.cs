using System.Collections.Concurrent;
using IERP.Common.Libraries.MemoryCache.Models;

namespace IERP.Common.Libraries.MemoryCache
{
    /// <summary>
    /// 
    /// </summary>
    public sealed partial class MemoryCaching
    {
        /// <summary>
        /// Private constructor
        /// </summary>
        private MemoryCaching()
        {
            this._memoryCache = new System.Runtime.Caching.MemoryCache(Guid.NewGuid().ToString());

            this._cacheKeysBeingHandled = new ConcurrentDictionary<string, CacheKeyBeingHandled>();
        }

        /// <summary>
        /// Get the instance of this cache
        /// </summary>
        public static MemoryCaching Instance => _lazy.Value;
    }
}
