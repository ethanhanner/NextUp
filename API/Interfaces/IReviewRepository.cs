using API.Models.DTO.Dashboard;

namespace API.Interfaces
{
    public interface IReviewRepository
    {
        Task<double?> GetAverageRatingByUserAsync(string userId);
        Task<IReadOnlyList<RecentReviewDto>> GetRecentReviewsByUserAsync(string userId);
        Task<int> GetReviewCountByUserAsync(string userId);
    }
}
