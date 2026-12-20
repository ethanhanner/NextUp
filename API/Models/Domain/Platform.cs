namespace API.Models.Domain
{
    public class Platform
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int IgdbId { get; set; }
        public required string Abbreviation { get; set; }
        public required string Name { get; set; }
        public required string Slug { get; set; }
    }
}
