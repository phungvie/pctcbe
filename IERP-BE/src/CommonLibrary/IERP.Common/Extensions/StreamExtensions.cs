namespace IERP.Common.Extensions
{
    public static class StreamExtensions
    {
        public static async Task<byte[]> ToArrayAsync(this Stream stream)
        {
            var memoryStream = new MemoryStream();
            await memoryStream.CopyToAsync(stream);
            return memoryStream.ToArray();
        }
    }
}
