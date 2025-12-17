using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Models;

namespace AdminGameManegement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminGameManementControllers : Controller
    {
        private readonly IAdminGameManegementService _gameService;


        public AdminGameManementControllers(IAdminGameManegementService gameService)
        {
            _gameService = gameService;
        }

        // Xem danh sách game Enable
        [HttpGet]
        public async Task<IActionResult> GetAllGames()
        {
            var games = await _gameService.GetListAllGame();
            return Ok(games);
        }


        // Tìm game theo tên
        [HttpGet("SearchGamesByName")]
        public async Task<IActionResult> SearchGamesByName([FromQuery] string name)
        {
            var result = await _gameService.GetGamesByGameName(name);
            return Ok(result);
        }


        // Xem top game bán chạy
        [HttpGet("GetTopSaleGames")]
        public async Task<IActionResult> GetTopSaleGames()
        {
            var result = await _gameService.GetTopSaleGameList();
            return Ok(result);
        }


        // Xem game mới
        [HttpGet("GetNewGames")]
        public async Task<IActionResult> GetNewGames()
        {
            var result = await _gameService.GetNewGameList();
            return Ok(result);
        }


        // Xem game theo seller
        [HttpGet("GetGamesBySeller")]
        public async Task<IActionResult> GetGamesBySeller(string sellerName)
        {
            var result = await _gameService.GetGamesBySellerName(sellerName);
            return Ok(result);
        }

 // GET: api/games/by-category/{categoryId}
        [HttpGet("GetByCategory")]
        public async Task<ActionResult<Game>> GetByCategory(string categoryId)
        {
            var games = await _gameService.searchGameByCategory(categoryId);
            return Ok(games);
        }

      

        // GET: api/games/{id}
        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<Game>> GetById(string id)
        {
            var game = await _gameService.GetGameById(id);
            if (game == null)
                return NotFound();

            return Ok(game);
        }


        // Lấy game đã bị Disable (Admin dùng để xem danh sách ẩn)
        [HttpGet("GetDisabledGames")]
        public async Task<IActionResult> GetDisabledGames()
        {
            var result = await _gameService.GetGameAfterDelete();
            return Ok(result);
        }

        // Xoá hoặc khôi phục game
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _gameService.DeleteGame(id);
            return Ok(new { message = "Cập nhật trạng thái thành công!" });
        }


  // Cập nhật thông tin game
        [HttpPut("UpdateGame/{id}")]
        public async Task<IActionResult> UpdateGame(string id,  string status)
        {
            await _gameService.UpdateGame(id, status); // Bạn có thể truyền category list nếu cần
            return Ok(new { message = "Cập nhật game thành công!" });
        }






    }
}
