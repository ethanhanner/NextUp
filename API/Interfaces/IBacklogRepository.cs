using API.Models.DTO.Backlog;
using API.Models.DTO.Dashboard;

namespace API.Interfaces
{
    public interface IBacklogRepository
    {
        Task<BacklogStatsDto> GetBacklogStatsAsync(string userId);
        Task<IReadOnlyList<CurrentlyPlayingDto>> GetCurrentlyPlayingAsync(string userId);
        Task<int> GetLoggedHoursForPlayingGamesAsync(string userId);
        Task<int> GetRemainingTimeToBeatAsync(string userId);
    }
}
