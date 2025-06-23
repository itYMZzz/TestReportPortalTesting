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
        public string Status { get; set; }

        public static bool IsSortedDescendingByStartTime(List<TestModel> tests)
        {
            for (int i = 0; i < tests.Count - 1; i++)
            {
                DateTime current = tests[i].StartTime;
                DateTime next = tests[i + 1].StartTime;

                if (current < next)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
