using Newtonsoft.Json;
using System.Text.RegularExpressions;
using IERP.Common.Constants;
using IERP.Common.Exceptions;

namespace IERP.Common.Extensions.JsonConverters
{
    public class DoubleJsonConverter : JsonConverter
    {
        private readonly double? _defaultValue;

        public DoubleJsonConverter() { }

        public DoubleJsonConverter(double? defaultValue = default(double))
        {
            _defaultValue = defaultValue;
        }

        public override bool CanConvert(Type typeToConvert)
        {
            return typeof(double).IsAssignableFrom(typeToConvert) || typeof(double?).IsAssignableFrom(typeToConvert);
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            var strValue = reader.Value?.ToString();
            if (string.IsNullOrWhiteSpace(strValue))
            {
                return _defaultValue;
            }
            // Validate real number
            Regex validateNumberRegex = new Regex(RegexConstants.FloatingPointNumber);
            if (!validateNumberRegex.IsMatch(strValue))
            {
                string propName = reader.Path?.Split(".")?.LastOrDefault();
                throw new InvalidArgumentException($"Can't convert [[{propName}]]: {reader.Value} to Double");
            }
            double value;
            if (double.TryParse(strValue, out value))
            {
                return value;
            }
            return default(double);
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
