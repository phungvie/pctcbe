using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Common.Extensions
{
    public static class JsonExtensions
    {
        public static string ToJsonString(this object obj, bool camelCase = false, bool indented = false, bool isIgnoreNull = true)
        {
            var options = new JsonSerializerSettings();
            options.DateFormatString = "dd/MM/yyyy HH:mm:ss";
            if (isIgnoreNull)
            {
                options.NullValueHandling = NullValueHandling.Ignore;
            }
            if (camelCase)
            {
                options.ContractResolver = new CamelCasePropertyNamesContractResolver();
            }
            if (indented)
            {
                options.Formatting = Formatting.Indented;
            }
            return JsonConvert.SerializeObject(obj, options);
        }

        public static T DeserializeObject<T>(this string json) => JsonConvert.DeserializeObject<T>(json);
    }
}
