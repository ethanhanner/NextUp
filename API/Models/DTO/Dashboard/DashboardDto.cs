namespace API.Models.DTO.Dashboard
{
    public class DashboardDto
    {
        public string UserName { get; set; } = string.Empty;
        public int BacklogCount { get; set; }
        public int CurrentlyPlayingCount { get; set; }
        public int CompletedCount { get; set; }
        public int ReviewCount { get; set; }
        public double? AverageRating { get; set; }
        public List<CurrentlyPlayingDto> CurrentlyPlaying { get; set; } = [];
        public List<RecentReviewDto> RecentReviews { get; set; } = [];
    }
}
