using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Framework.CustomWrappers
{
    public class FlexibleDateTimeConverter : JsonConverter<DateTime>
    {
        private readonly string[] formats = new[]
        {
            "dd.MM.yyyy HH:mm:ss",
            "yyyy/MM/dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd HH:mm:ss",
        };

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var raw = reader.GetString();

            int dotIndex = raw.IndexOf('.');
            if (dotIndex > 0)
            {
                raw = raw.Substring(0, dotIndex);
            }

            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                return result;

            throw new JsonException($"Невозможно спарсить строку: {raw}");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:ss"));
        }
    }
}
