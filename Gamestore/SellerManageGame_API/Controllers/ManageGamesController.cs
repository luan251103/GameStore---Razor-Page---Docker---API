using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using SellerManageGame_API.DTO;

namespace SellerManageGame_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManageGamesController : ControllerBase
    {
        private readonly ISellerService _service;

        public ManageGamesController(ISellerService service)
        {
            _service = service;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllCate()
        {
            return Ok(await _service.GetAllCate());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameDetails(string id)
        {
            return Ok(await _service.GetGameDetails(id));
        }
        [HttpGet]
        public async Task<IActionResult> GetCategoriesOfThisGame(string item)
        { 
            return Ok(await _service.GetCategoriesOfThisGame(item));
        }

        [HttpPost]
        public async Task<IActionResult> AddGame([FromBody] AddGameRequest item)
        {
            var game = new Game()
            {
                GameName = item.GameName,
                Price = item.Price,
                Picture = item.Picture,
                Date = item.Date,
                Description = item.Description,
                Configuration = item.Configuration,
                SellerName = item.SellerName,
                Status = item.Status,
                DownloadFile = item.DownloadFile

            };
            await _service.AddGame(game, item.Item2); 
            Console.WriteLine("Item2 List: " + (item.Item2 != null ? string.Join(", ", item.Item2) : "NULL"));


            return Ok(new { message = "Game added successfully!" });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateGame([FromBody] UpdateGameRequest item) 
        {
            var game = new Game()
            {
                Gid = item.Id,
                GameName = item.GameName,
                Price = item.Price,
                Picture = item.Picture,
                Date = item.Date,
                Description = item.Description,
                Configuration = item.Configuration,
                SellerName = item.SellerName,
                Status = item.Status,
                DownloadFile = item.DownloadFile

            };
            await _service.UpdateGame(game, item.Item2);
            Console.WriteLine("Item2 List: " + (item.Item2 != null ? string.Join(", ", item.Item2) : "NULL"));

            return Ok(new { message = "Game updated successfully!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(string id) 
        {
            await _service.DeleteGame(id);
            return Ok();
        }

        [HttpGet("sellername")]
        public async Task<IActionResult> GetMyGames(string sellername)
        {
            return Ok(await _service.GetMyGames(sellername));
        }
    }
}
