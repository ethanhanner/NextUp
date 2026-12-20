namespace API.Models.Domain
{
    public class Game
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int IgdbId { get; set; }
        public required string Name { get; set; }
        public required string Slug { get; set; }
        public double CriticScore { get; set; }
        public int CriticScoreCount { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public string Summary { get; set; } = string.Empty;
        public int TimeToBeatNormally { get; set; }
        public int TimeToBeatHastily { get; set; }
        public int TimeToBeatCompletely { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
        public DateTime IgdbUpdatedAt { get; set; }
        public DateTime LastSyncedAt { get; set; }

        public ICollection<Genre> Genres { get; set; } = [];
        public ICollection<Platform> Platforms { get; set; } = [];

        public int? CoverArtId { get; set; }
        public Image? CoverArt { get; set; }

        public int EsrbRatingId { get; set; }
        public EsrbRating EsrbRating { get; set; } = null!;
    }
}
