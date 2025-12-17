using AdminGameWaitList_API.DTO;
using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace AdminGameWaitList_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminGameWaitListController : ControllerBase
    {

        private readonly IAdminGameWaitListService _adminGameWaitListService;


        public AdminGameWaitListController(IAdminGameWaitListService adminGameWaitListService)
        {
            _adminGameWaitListService = adminGameWaitListService;
        }


        // GET: api/AdminGameWaitList/all
        [HttpGet("GetAllGames")]
        public async Task<ActionResult<IEnumerable<GameDTO>>> GetAllGames()
        {
            var games = await _adminGameWaitListService.GetListAllGame();
            return Ok(games);
        }

        // GET: api/AdminGameWaitList/approved
        [HttpGet("GetApprovedGames")]
        public async Task<ActionResult<IEnumerable<GameDTO>>> GetApprovedGames()
        {
            var games = await _adminGameWaitListService.GetGameApproveAll();
            return Ok(games);
        }

        // PUT: api/AdminGameWaitList/approve/{username}
        [HttpPut("ApproveGame/{GameID}")]
        public async Task<ActionResult<GameDTO>> ApproveGame(string GameID)
        {
            var game = await _adminGameWaitListService.ApproveGame(GameID);
            if (game == null)
                return NotFound($"Game by id {GameID} not found or already approved.");

            return Ok(game);
        }





    }
}
