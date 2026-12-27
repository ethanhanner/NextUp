using API.Common.Enums;
using API.Interfaces;
using API.Models.DTO.Backlog;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repository
{
    public class BacklogRepository : IBacklogRepository
    {
        private readonly AppDbContext _context;

        public BacklogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BacklogStatsDto> GetBacklogStatsAsync(string userId)
        {
            var stats = await _context.BacklogEntries
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .GroupBy(b => b.UserId)
                .Select(g => new BacklogStatsDto
                {
                    Total = g.Count(b => b.Status != Status.Dropped),
                    Playing = g.Count(b => b.Status == Status.Playing),
                    Completed = g.Count(b => b.Status == Status.Completed)
                })
                .FirstOrDefaultAsync();

            return stats ?? new BacklogStatsDto();
        }
    }
}
