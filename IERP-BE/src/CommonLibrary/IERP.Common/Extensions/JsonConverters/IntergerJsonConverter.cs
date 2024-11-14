using Newtonsoft.Json;
using System.Text.RegularExpressions;
using IERP.Common.Constants;
using IERP.Common.Exceptions;

namespace IERP.Common.Extensions.JsonConverters
{
    public class IntergerJsonConverter : JsonConverter
    {
        private readonly int? _defaultValue;

        public IntergerJsonConverter() { }

        public IntergerJsonConverter(int? defaultValue = default(int))
        {
            _defaultValue = defaultValue;
        }

        public override bool CanConvert(Type typeToConvert)
        {
            return typeof(int).IsAssignableFrom(typeToConvert) || typeof(int?).IsAssignableFrom(typeToConvert);
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            var strValue = reader.Value?.ToString();
            if (string.IsNullOrWhiteSpace(strValue))
            {
                return _defaultValue;
            }
            // Validate real number
            Regex validateNumberRegex = new Regex(RegexConstants.IntegerNumber);
            Regex validatefloatRegex = new Regex(RegexConstants.FloatingPointNumber);
            if (!(validateNumberRegex.IsMatch(strValue) || validatefloatRegex.IsMatch(strValue)))
            {
                string propName = reader.Path?.Split(".")?.LastOrDefault();
                throw new InvalidArgumentException($"Can't convert [[{propName}]]: {reader.Value} to Interger");
            }
            int value;
            if (int.TryParse(strValue, out value))
            {
                return value;
            }
            return default(int);
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
