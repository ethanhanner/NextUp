namespace NextUp.API.Models.DTO
{
    public class AddAgeRatingDto
    {
        public required string Rating { get; set; }
        public int IgdbId { get; set; }
        public required IFormFile ImageUpload { get; set; }
    }
}
