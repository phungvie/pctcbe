using Microsoft.AspNetCore.Http;

namespace IERP.Common.Extensions
{
    public static class HttpRequestExtensions
    {
        public static Dictionary<string, string> ToDictionary(this IQueryCollection query)
        {
            return query.Keys.ToDictionary(k => k, v => (string)query[v]);
        }
    }
}
