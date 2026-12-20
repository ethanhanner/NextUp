using API.Common.Enums;

namespace API.Models.Domain
{
    public class BacklogEntry
    {
        public int Id { get; set; }
        public Status Status { get; set; }
        public int TimePlayed { get; set; } // stored in seconds
        public DateOnly DateAdded { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateOnly? DateStarted { get; set; }
        public DateOnly? DateCompleted { get; set; }
        public DateOnly? DateDropped { get; set; }

        // User (required)
        public required string UserId { get; set; }
        public AppUser User { get; set; } = null!;

        // Game (required)
        public required string GameId { get; set; }
        public Game Game { get; set; } = null!;

        // Platform (optional)
        public string? PlatformId { get; set; }
        public Platform? Platform { get; set; }
    }
}
