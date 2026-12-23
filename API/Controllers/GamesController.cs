using API.Interfaces;
using API.Models.DTO.Games;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class GamesController : BaseApiController
    {
        private readonly IIgdbApiService _igdbService;

        public GamesController(IIgdbApiService igdbService)
        {
            _igdbService = igdbService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<GameSearchResultDto>>> SearchIgdbGames([FromQuery] string term)
        {
            var results = await _igdbService.SearchGamesAsync(term);
            return Ok(results);
        }
    }
}
