using API.Common.Enums;
using API.Interfaces;
using API.Models.DTO.Backlog;
using API.Models.DTO.Dashboard;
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
                    Total = g.Count(),
                    Active = g.Count(b => b.Status != Status.Dropped && b.Status != Status.Completed),
                    Playing = g.Count(b => b.Status == Status.Playing),
                    Completed = g.Count(b => b.Status == Status.Completed)
                })
                .FirstOrDefaultAsync();

            return stats ?? new BacklogStatsDto();
        }

        // Returns first two games in the user's backlog that have the status of Playing, sorted by most recent DateStarted
        public async Task<IReadOnlyList<CurrentlyPlayingDto>> GetCurrentlyPlayingAsync(string userId)
        {
            return await _context.BacklogEntries
                .AsNoTracking()
                .Where(b =>
                    b.UserId == userId &&
                    b.Status == Status.Playing)
                .OrderByDescending(b => b.DateStarted)
                .ThenByDescending(b => b.Id)
                .Select(b => new CurrentlyPlayingDto
                {
                    GameId = b.GameId,
                    Name = b.Game.Name,
                    CoverArtUrl = b.Game.CoverArt != null
                        ? b.Game.CoverArt.FileName
                        : string.Empty,
                    Platform = b.Platform != null
                        ? b.Platform.Abbreviation
                        : string.Empty,
                    Genre = b.Game.Genres
                        .Select(g => g.Name)
                        .FirstOrDefault() ?? string.Empty,
                    TimeToBeat = b.Game.TimeToBeatNormally,
                    TimePlayed = b.TimePlayed,
                    DateStarted = b.DateStarted
                })
                .Take(2)
                .ToListAsync();
        }

        // Returns an int representing the number of seconds logged in games with the Playing status for the specified user
        public async Task<int> GetLoggedHoursForPlayingGamesAsync(string userId)
        {
            return await _context.BacklogEntries
                .Where(b =>
                    b.UserId == userId &&
                    b.Status == Status.Playing)
                .SumAsync(b => b.TimePlayed);
        }

        public async Task<int> GetRemainingTimeToBeatAsync(string userId)
        {
            return await _context.BacklogEntries
                .Where(b =>
                    b.UserId == userId &&
                    b.Status != Status.Dropped &&
                    b.Status != Status.Completed)
                .SumAsync(b => b.Game.TimeToBeatNormally);
        }
    }
}
