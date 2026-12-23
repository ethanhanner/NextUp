namespace API.Models.DTO.Games
{
    public class GameSearchResultDto
    {
        public int IgdbId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
        public DateOnly? ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = [];
        public List<string> Platforms { get; set; } = [];
    }
}
