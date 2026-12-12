namespace NextUp.API.Models.DTO
{
    public class EditAgeRatingDto
    {
        public required string Rating { get; set; }
        public int IgdbId { get; set; }
        public IFormFile? ImageUpload { get; set; }
    }
}
