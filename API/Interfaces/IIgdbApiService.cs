using API.Models.DTO.Games;

namespace API.Interfaces
{
    public interface IIgdbApiService
    {
        Task<IReadOnlyList<GameSearchResultDto>> SearchGamesAsync(string searchTerm, CancellationToken cancellationToken = default);
    }
}
