using System.Text.Json;
using System.Text.Json.Serialization;

namespace IERP.Common.Extensions.JsonConverters
{
    public class DateFormatJsonConverter : JsonConverter<DateTime?>
    {
        //public override bool CanConvert(Type typeToConvert)
        //{
        //    throw new NotImplementedException();
        //}

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.GetDateTime();
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("dd/MM/yyyy"));
        }
    }
}
