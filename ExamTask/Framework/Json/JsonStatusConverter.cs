using System.Text.Json;
using System.Text.Json.Serialization;

namespace Framework.Json
{
    public class StatusConverter : JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var status = reader.GetString();
            return status?.ToUpperInvariant();
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}
