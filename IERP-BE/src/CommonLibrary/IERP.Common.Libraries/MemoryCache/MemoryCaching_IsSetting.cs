namespace IERP.Common.Libraries.MemoryCache
{
    public sealed partial class MemoryCaching
    {
        /// <summary>
        /// Returns the current state
        /// </summary>
        /// <returns>Returns true if a non-abortable setting opertaion is taking place</returns>
        internal bool IsSetting()
        {
            return this._isSetting;
        }
    }
}
