using Framework.Json;
using System.Text.Json;

namespace Framework.Utils
{
    public class JsonOptionsFactory
    {
        public static JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new JsonSerializerOptions();

            options.Converters.Add(new FlexibleDateTimeConverter());

            return options;
        }
    }
}
