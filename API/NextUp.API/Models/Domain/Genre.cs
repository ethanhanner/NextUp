namespace NextUp.API.Models.Domain
{
    public class Genre
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int IGDBId { get; set; }
        public required string Name { get; set; }
        public required string Slug { get; set; }

        public ICollection<Game> Games { get; set; } = [];
    }
}
