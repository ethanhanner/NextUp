using API.Interfaces;
using API.Models.DTO.Dashboard;

namespace API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardDto> GetDashboardAsync(string userId)
        {
            var stats = await _unitOfWork.BacklogRepository.GetBacklogStatsAsync(userId);
            var averageRating = await _unitOfWork.ReviewRepository.GetAverageRatingByUserAsync(userId);
            var reviewCount = await _unitOfWork.ReviewRepository.GetReviewCountByUserAsync(userId);
            var currentlyPlaying = await _unitOfWork.BacklogRepository.GetCurrentlyPlayingAsync(userId);
            var recentReviews = await _unitOfWork.ReviewRepository.GetRecentReviewsByUserAsync(userId);
            var estTimeToBeat = await _unitOfWork.BacklogRepository.GetRemainingTimeToBeatAsync(userId);
            var loggedPlayingTime = await _unitOfWork.BacklogRepository.GetLoggedHoursForPlayingGamesAsync(userId);

            return new DashboardDto
            {
                BacklogTotalCount = stats?.Total ?? 0,
                BacklogActiveCount = stats?.Active ?? 0,
                CurrentlyPlayingCount = stats?.Playing ?? 0,
                CompletedCount = stats?.Completed ?? 0,
                ReviewCount = reviewCount,
                AverageRating = averageRating,
                EstTimeToBeatBacklog = estTimeToBeat,
                LoggedHours = loggedPlayingTime,
                CurrentlyPlaying = currentlyPlaying,
                RecentReviews = recentReviews
            };
        }
    }
}
