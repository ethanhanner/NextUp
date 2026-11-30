using Microsoft.AspNetCore.Mvc;
using NextUp.API.Data;
using NextUp.API.Interfaces;

namespace NextUp.API.Controllers
{
    public class GamesController : BaseApiController
    {
        private readonly IGameRepository _gameRepository;
        private readonly IUploadService _uploadService;

        public GamesController(IGameRepository gameRepository, IUploadService uploadService)
        {
            _gameRepository = gameRepository;
            _uploadService = uploadService;
        }
    }
}
