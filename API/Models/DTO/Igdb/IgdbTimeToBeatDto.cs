using System.Text.Json.Serialization;

namespace API.Models.DTO.Igdb
{
    public class IgdbTimeToBeatDto
    {
        [JsonPropertyName("completely")]
        public int Completely { get; set; }

        [JsonPropertyName("hastily")]
        public int Hastily { get; set; }

        [JsonPropertyName("normally")]
        public int Normally { get; set; }
    }
}
