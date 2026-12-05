using System.Text.Json.Serialization;

namespace NextUp.API.Models.Domain
{
    public class Platform
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int IGDBId { get; set; }
        public required string Abbreviation { get; set; }
        public required string Name { get; set; }
        public required string Slug { get; set; }
        public int? LogoId { get; set; }
        public Image? LogoImage { get; set; }
        public ICollection<Game> Games { get; set; } = [];
    }
}
