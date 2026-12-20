namespace API.Models.Domain
{
    public class EsrbRating
    {
        public int Id { get; set; }
        public required string Abbreviation { get; set; }
        public required string Name { get; set; }
        public int IgdbId { get; set; }
    }
}
