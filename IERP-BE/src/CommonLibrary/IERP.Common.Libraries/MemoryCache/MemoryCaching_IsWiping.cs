namespace IERP.Common.Libraries.MemoryCache
{
    public sealed partial class MemoryCaching
    {
        /// <summary>
        /// Returns the current state
        /// </summary>
        /// <returns>Returns true if the wipe operation is currently being executed</returns>
        internal bool IsWiping()
        {
            return this._isWiping;
        }
    }
}
