using System.Text.Json.Serialization;

namespace Framework.Models
{
    public record TestModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("sid")]
        public string Sid { get; set; }

        [JsonPropertyName("projectName")]
        public string ProjectName { get; set; }

        [JsonPropertyName("duration")]
        public string Duration { get; set; }

        [JsonPropertyName("method")]
        public string Method { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("env")]
        public string Env { get; set; }

        [JsonPropertyName("startTime")]
        public string? StartTime { get; set; }

        [JsonPropertyName("browser")]
        public string Browser { get; set; }
        
        [JsonPropertyName("endTime")]
        public string EndTime { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        public static bool IsSortedDescending(List<TestModel> tests)
        {
            for (int i = 0; i < tests.Count - 1; i++)
            {
                DateTime current = DateTime.Parse(tests[i].StartTime);
                DateTime next = DateTime.Parse(tests[i + 1].StartTime);

                if (current < next)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
