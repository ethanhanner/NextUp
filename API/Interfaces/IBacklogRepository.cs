using API.Models.DTO.Backlog;

namespace API.Interfaces
{
    public interface IBacklogRepository
    {
        Task<BacklogStatsDto> GetBacklogStatsAsync(string userId);
    }
}
