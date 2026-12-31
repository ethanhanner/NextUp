namespace API.Models.DTO.Dashboard
{
    public class DashboardDto
    {
        public int BacklogTotalCount { get; set; }
        public int BacklogActiveCount { get; set; }
        public int CurrentlyPlayingCount { get; set; }
        public int CompletedCount { get; set; }
        public int ReviewCount { get; set; }
        public double? AverageRating { get; set; }
        public int EstTimeToBeatBacklog { get; set; }
        public int LoggedHours { get; set; }
        public IReadOnlyList<CurrentlyPlayingDto> CurrentlyPlaying { get; set; } = [];
        public IReadOnlyList<RecentReviewDto> RecentReviews { get; set; } = [];
    }
}
