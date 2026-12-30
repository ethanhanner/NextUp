namespace API.Models.Domain
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public required string Content { get; set; }
        public int TimePlayed { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        public string? PlatformId { get; set; }
        public Platform? PlatformPlayedOn { get; set; }

        public required string GameId { get; set; }
        public Game Game { get; set; } = null!;

        public required string UserId { get; set; }
        public AppUser User { get; set; } = null!;
    }
}
