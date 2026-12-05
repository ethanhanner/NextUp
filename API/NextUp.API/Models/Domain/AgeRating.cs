using System.Text.Json.Serialization;

namespace NextUp.API.Models.Domain
{
    public class AgeRating
    {
        public int Id { get; set; }
        public required string Rating { get; set; }
        public int IGDBId { get; set; }
        public int ImageId { get; set; }
        public Image Image { get; set; } = null!;
    }
}
