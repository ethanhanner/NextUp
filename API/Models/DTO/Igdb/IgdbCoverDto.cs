using System.Text.Json.Serialization;

namespace API.Models.DTO.Igdb
{
    public class IgdbCoverDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;
    }
}
