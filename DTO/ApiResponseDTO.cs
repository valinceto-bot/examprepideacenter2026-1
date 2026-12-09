using System.Text.Json.Serialization;

namespace Idea_centerEXAMPREP2026.DTO
{
    public class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("id")]
        public string? IdeaId { get; set; }
    }
}
