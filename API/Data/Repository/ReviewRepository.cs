using API.Interfaces;
using API.Models.DTO.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repository
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<double?> GetAverageRatingByUserAsync(string userId)
        {
            return await _context.Reviews
                .Where(r => r.UserId == userId)
                .AverageAsync(r => (double?)r.Rating);
        }

        public async Task<IReadOnlyList<RecentReviewDto>> GetRecentReviewsByUserAsync(string userId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new RecentReviewDto
                {
                    ReviewId = r.Id,
                    GameName = r.Game.Name,
                    Platform = r.PlatformPlayedOn != null
                        ? r.PlatformPlayedOn.Abbreviation
                        : string.Empty,
                    ReviewDate = DateOnly.FromDateTime(r.CreatedDate),
                    TimePlayed = r.TimePlayed,
                    Rating = r.Rating,
                    Content = r.Content
                })
                .Take(2)
                .ToListAsync();
        }

        public async Task<int> GetReviewCountByUserAsync(string userId)
        {
            return await _context.Reviews
                .CountAsync(r => r.UserId == userId);
        }
    }
}
