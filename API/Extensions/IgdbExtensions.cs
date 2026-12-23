using API.Models.DTO.Games;
using API.Models.DTO.Igdb;

namespace API.Extensions
{
    public static class IgdbExtensions
    {
        public static GameSearchResultDto ToGameSearchResultDto(this IgdbGameSearchDto game)
        {
            return new GameSearchResultDto
            {
                IgdbId = game.Id,
                Name = game.Name,
                CoverUrl = NormalizeCoverUrl(game.Cover?.Url),
                ReleaseDate = ToDateOnly(game.FirstReleaseDate),
                Genres = game.Genres
                    .Select(g => g.Name)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .ToList(),
                Platforms = game.Platforms
                    .Select(p => p.Abbreviation)
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .ToList()
            };
        }

        private static string NormalizeCoverUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;

            return url.StartsWith("//")
                ? $"https:{url}"
                : url;
        }

        private static DateOnly? ToDateOnly(long? unixTimestamp)
        {
            if (unixTimestamp is null) return null;

            return DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(unixTimestamp.Value).UtcDateTime);
        }
    }
}
