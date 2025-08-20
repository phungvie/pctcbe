namespace IERP.Common.Libraries.MemoryCache
{
    public sealed partial class MemoryCaching
    {
        /// <summary>
        /// Iterate though all keys 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetKeys()
        {
            return this._memoryCache.Select(x => x.Key);
        }
    }
}
