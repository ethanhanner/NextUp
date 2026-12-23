using API.Extensions;
using API.Interfaces;
using API.Models.DTO.Games;
using API.Models.DTO.Igdb;
using System.Text;

namespace API.Services
{
    public class IgdbApiService : IIgdbApiService
    {
        private readonly HttpClient _httpClient;

        public IgdbApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<GameSearchResultDto>> SearchGamesAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            var sanitizedSearch = searchTerm.Replace("\"", "\\\"");

            var query = $"""
                            search "{sanitizedSearch}";
                            fields id, name, cover.id, cover.url, first_release_date, genres.id, genres.name, genres.slug, platforms.id, platforms.abbreviation, platforms.name, platforms.slug;
                            where game_type != (1, 3, 5, 13, 14);
                            limit 10;
                         """;
            
            using var content = new StringContent(query, Encoding.UTF8, "text/plain");
            using var response = await _httpClient.PostAsync("games", content, cancellationToken);

            response.EnsureSuccessStatusCode();

            var games = await response.Content.ReadFromJsonAsync<List<IgdbGameSearchDto>>(cancellationToken) ?? [];

            return games
                .Select(g => g.ToGameSearchResultDto())
                .ToList();
        }
    }
}
