using API.Common.Enums;

namespace API.Models.DTO.Dashboard
{
    public class CurrentlyPlayingDto
    {
        public required string GameId { get; set; }
        public required string Name { get; set; }
        public string CoverArtUrl { get; set; } = string.Empty;
        public Status Status { get; set; }
        public string Platform { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int TimeToBeat { get; set; }
        public int TimePlayed { get; set; }
        public DateOnly DateStarted { get; set; }
    }
}
