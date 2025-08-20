using IERP.Common.Libraries.MemoryCache.Interfaces;

namespace IERP.Common.Libraries.MemoryCache
{
    public sealed partial class MemoryCaching
    {
        /// <summary>
        /// Flush will remove all cache entries, but not block any set operations
        /// </summary>
        public void Flush()
        {
            if (this._isWiping) { return; }

            var keys = this._memoryCache.Select(x => x.Key);

            Parallel.ForEach(keys, x => ((IMemoryCacheDirect)this).Remove(x));
        }
    }
}
