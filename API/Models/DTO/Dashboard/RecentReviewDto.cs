namespace API.Models.DTO.Dashboard
{
    public class RecentReviewDto
    {
        public int ReviewId { get; set; }
        public required string GameName { get; set; }
        public string? Platform { get; set; }
        public DateOnly ReviewDate { get; set; }
        public int TimePlayed { get; set; }
        public int Rating { get; set; }
        public required string Content { get; set; }
    }
}
