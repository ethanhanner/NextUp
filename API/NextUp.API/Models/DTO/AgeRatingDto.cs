namespace NextUp.API.Models.DTO
{
    public class AgeRatingDto
    {
        public int Id { get; set; }
        public required string Rating { get; set; }
        public int IGDBId { get; set; }
        public required string ImageUrl { get; set; }
    }
}
