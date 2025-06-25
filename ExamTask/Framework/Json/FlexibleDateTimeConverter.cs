using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Framework.Json
{
    public class FlexibleDateTimeConverter : JsonConverter<DateTime>
    {
        private const string CurrentFormat = "yyyy-MM-ddTHH:mm:ss";
        private readonly string[] Formats =
        {
            "dd.MM.yyyy HH:mm:ss",
            "yyyy/MM/dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd HH:mm:ss",
        };

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var raw = reader.GetString();

            var dotIndex = raw.IndexOf('.');
            if (dotIndex > 0)
            {
                raw = raw.Substring(0, dotIndex);
            }

            if (DateTime.TryParseExact(raw, Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                return result;

            throw new JsonException($"Невозможно спарсить строку: {raw}");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(CurrentFormat));
        }
    }
}
