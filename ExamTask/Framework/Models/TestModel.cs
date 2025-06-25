using Framework.Json;
using System.Text.Json.Serialization;

namespace Framework.Models
{
    public record TestModel
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("sid")]
        public string Sid { get; set; }

        [JsonPropertyName("projectName")]
        public string ProjectName { get; set; }

        [JsonPropertyName("duration")]
        public TimeSpan? Duration { get; set; }

        [JsonPropertyName("method")]
        public string Method { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("env")]
        public string Env { get; set; }

        [JsonPropertyName("startTime")]
        public DateTime StartTime { get; set; }

        [JsonPropertyName("browser")]
        public string Browser { get; set; }
        
        [JsonPropertyName("endTime")]
        public DateTime? EndTime { get; set; }

        [JsonPropertyName("status")]
        [JsonConverter(typeof(StatusConverter))]
        public string Status { get; set; }
    }
}
