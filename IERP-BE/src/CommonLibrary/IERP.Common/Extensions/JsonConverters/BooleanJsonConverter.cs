using Newtonsoft.Json;
using IERP.Common.Enums;

namespace IERP.Common.Extensions.JsonConverters
{
    public class BooleanJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type typeToConvert)
        {
            if (typeToConvert == typeof(string) || typeToConvert == typeof(bool) || typeToConvert == typeof(bool?))
            {
                return true;
            }
            return false;
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            var value = reader.Value?.ToString();
            if (value == null || string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            ExcellBooleanType inkBooleanType = EnumHelper.GetValueFromDescription<ExcellBooleanType>(value.ToString()?.ToLower()) ?? ExcellBooleanType.False;
            switch (inkBooleanType)
            {
                case ExcellBooleanType.Yes:
                case ExcellBooleanType.True:
                    return true;
                default:
                    return false;
            }
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
