using System.Text.Json.Serialization;

namespace NextUp.API.Models.Domain
{
    public class Game
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int IGDBId { get; set; }
        public required string Name { get; set; }
        public required string Slug { get; set; }
        public double CriticScore { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public string Summary { get; set; } = string.Empty;
        public int TimeToBeat { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<Genre> Genres { get; set; } = [];
        public ICollection<Platform> Platforms { get; set; } = [];

        public int? CoverArtId { get; set; }
        public Image? CoverArt { get; set; }

        public int AgeRatingId { get; set; }
        public AgeRating Rating { get; set; } = null!;
    }
}
