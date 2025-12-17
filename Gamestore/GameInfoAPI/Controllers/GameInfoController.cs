using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;

namespace GameInfo_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameInfoController : ControllerBase
    {
        private readonly IGameService _gameService;
        private readonly ICheckProfileGameService _checkProfileGameService;

        public GameInfoController(IGameService gameService, ICheckProfileGameService checkProfileGameService)
        {
            _gameService = gameService;
            _checkProfileGameService = checkProfileGameService;
        }

        [HttpGet("GetAllGames")]
        public async Task<IEnumerable<Game>> GetListAllGame() => await _gameService.GetListAllGame();

        [HttpGet("GetNewGames")]
        public async Task<IEnumerable<Game>> GetGetNewGameList() => await _gameService.GetNewGameList();

        [HttpGet("GetTopSaleGames")]
        public async Task<IEnumerable<Game>> GetTopSaleGameList() => await _gameService.GetTopSaleGameList();

        [HttpGet("GetGameByID/{id}")]
        public async Task<IActionResult> GetGameByID(string id)
        {
            var game = await _gameService.GetGameById(id);
            if (game == null)
            {
                return NotFound();
            }
            return Ok(game);
        }

        [HttpGet("GetCategoriesByGameID/{id}")]
        public async Task<IEnumerable<Category>> GetCategoriesByGameId(string id)
        {
            var categories = await _gameService.GetCategoriesByGameId(id);
            return categories;
        }

        [HttpGet("GetFeedbackByGameID/{id}")]
        public async Task<IEnumerable<Feedback>> GetAllFeedbackByGID(string id)
        {
            var feedback = await _gameService.GetAllFeedbackByGID(id);

            return feedback;
        }

        [HttpGet("GetCheckLibrary")]
        public async Task<IActionResult> CheckLibrary([FromQuery] string username, [FromQuery] string gid)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(gid))
            {
                return NotFound();
            }

            var result = await _checkProfileGameService.GetCheckLibrary(username, gid);
            return Ok(result); // Trả về true/false dưới dạng JSON
        }

        [HttpGet("GetProfileByUsername/{username}")]
        public async Task<IActionResult> GetProfileByUsername(string username)
        {
            var profile = await _checkProfileGameService.GetProfileByUsername(username);

            if (profile == null)
            {
                return NotFound();
            }

            return Ok(profile);
        }

        [HttpGet("GetUserLibraryByUsername/{username}")]
        public async Task<IEnumerable<Game>> GetUserLibrary(string username)
        {
            var profile = await _checkProfileGameService.GetProfileByUsername(username);
            var library = await _checkProfileGameService.GetUserLibrary(profile);

            return library;
        }

        [HttpGet("GetSellerGamesBySellerName/{sellername}")]
        public async Task<IEnumerable<Game>> GetGamesBySellerName(string sellername)
        {
            var games = await _gameService.GetGamesBySellerName(sellername);

            return games;
        }

        [HttpGet("GetGamesByGameName/{gamename}")]
        public async Task<IEnumerable<Game>> GetGamesByGameName(string gamename)
        {
            var games = await _gameService.GetGamesByGameName(gamename);

            return games;
        }
        [HttpGet("SearchGameByCategory/{id}")]
        public async Task<IEnumerable<Game>> SearchGameByCategory(string id)
        {
            var games = await _gameService.searchGameByCategory(id);
            return games;
        }

    }
}
