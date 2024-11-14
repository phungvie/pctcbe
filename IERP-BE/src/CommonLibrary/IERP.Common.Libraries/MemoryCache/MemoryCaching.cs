using System.Collections.Concurrent;
using System.Runtime.Caching;
using IERP.Common.Libraries.MemoryCache.Interfaces;
using IERP.Common.Libraries.MemoryCache.Models;

namespace IERP.Common.Libraries.MemoryCache
{
    public sealed partial class MemoryCaching : IMemoryCacheDirect
    {
        /// <summary>
        /// Singleton instance of the <see cref="MemoryCaching"/> class
        /// </summary>
        private static readonly Lazy<MemoryCaching> _lazy = new Lazy<MemoryCaching>(() => new MemoryCaching());

        /// <summary>
        /// The wrapped memory cache
        /// </summary>
        private System.Runtime.Caching.MemoryCache _memoryCache;

        /// <summary>
        /// Optional default cache item policy to use if one isn't provided in each call
        /// </summary>
        public CacheItemPolicy DefaultPolicy { get; set; } = null;

        /// <summary>
        /// Collection of all cache keys currently executing a function to set a cache item
        /// </summary>
        private ConcurrentDictionary<string, CacheKeyBeingHandled> _cacheKeysBeingHandled;

        /// <summary>
        /// Locker object
        /// </summary>
        private object _wipeLock = new object();

        /// <summary>
        /// State flag indicating whether the wipe method is currently being executed
        /// </summary>
        private bool _isWiping = false;

        /// <summary>
        /// Locker object, used to lock set operations when a wipe is in progress
        /// </summary>
        private object _setLock = new object();

        /// <summary>
        /// State flag indicating whether any non-waitable set action is currently being executed
        /// </summary>
        private bool _isSetting = false;
    }
}
