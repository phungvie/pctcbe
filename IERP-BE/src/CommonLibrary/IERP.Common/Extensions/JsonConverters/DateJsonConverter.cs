using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using IERP.Common.Constants;
using IERP.Common.Exceptions;

namespace IERP.Common.Extensions.JsonConverters
{
    public class DateJsonConverter : JsonConverter
    {
        private readonly string _dateTimeFormat;

        public DateJsonConverter()
        {
            _dateTimeFormat = "dd/MM/yyyy";
        }

        public DateJsonConverter(string dateTimeFormat)
        {
            _dateTimeFormat = dateTimeFormat;
        }

        public override bool CanConvert(Type typeToConvert)
        {
            if (typeToConvert == typeof(string) || typeToConvert == typeof(DateTime) || typeToConvert == typeof(DateTime?))
            {
                return true;
            }
            return false;
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            var strValue = reader.Value?.ToString();
            if (string.IsNullOrWhiteSpace(strValue))
                return null;

            Regex validateDateRegex = new Regex(RegexConstants.ShortDate);
            if (!validateDateRegex.IsMatch(strValue))
            {
                string propName = reader.Path?.Split(".")?.LastOrDefault();
                throw new InvalidArgumentException($"Can't convert [[{propName}]]: {reader.Value} to Date");
            }

            if (DateTime.TryParseExact(strValue, _dateTimeFormat, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime value))
            {
                return value;
            }
            
            string propertyName = reader.Path;
            throw new InvalidArgumentException($"The format of the column: {propertyName} with value {reader.Value} is incorrect. Please provide the correct format as {_dateTimeFormat}.");
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            if (value is DateTime dateTime)
            {
                writer.WriteValue(dateTime.ToString(_dateTimeFormat, CultureInfo.InvariantCulture));
            }
            else
            {
                writer.WriteNull();
            }
        }
    }
}