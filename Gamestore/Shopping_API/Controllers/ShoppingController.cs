using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Shopping_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingController : ControllerBase
    {
        private readonly IGameService _gameService;
        private readonly IProfileService _profileService;
        private readonly IOrderDetailSevice _orderDetailSevice;
        private readonly IOrderSevice _orderSevice;
        private readonly IMoneyManagementService _moneyManagementService;

        public ShoppingController(IGameService gameService, IProfileService profileService,
                                  IOrderDetailSevice orderDetailSevice, IOrderSevice orderSevice,
                                  IMoneyManagementService moneyManagementService)
        {
            _gameService = gameService;
            _profileService = profileService;
            _orderDetailSevice = orderDetailSevice;
            _orderSevice = orderSevice;
            _moneyManagementService = moneyManagementService;
        }

        // Thêm game vào giỏ hàng
        [HttpPost("AddCard")]
        public async Task<IActionResult> AddCard([FromQuery] string gid, [FromQuery] string uid)
        {
            if (string.IsNullOrEmpty(gid) || string.IsNullOrEmpty(uid))
                return BadRequest("Game ID và User ID không được để trống.");

            await _gameService.AddCard(gid, uid);
            return Ok("Game đã được thêm vào giỏ hàng.");
        }

        // Lấy danh sách game trong giỏ hàng
        [HttpGet("GetCard/{uid}")]
        public async Task<ActionResult<IEnumerable<Game>>> GetCard(string uid)
        {
            if (string.IsNullOrEmpty(uid))
                return BadRequest("User ID không được để trống.");

            var games = await _gameService.GetCard(uid);
            return Ok(games);
        }

        // Xóa game khỏi giỏ hàng trong hệ thống
        [HttpDelete("DeleteGameFromCart")]
        public async Task<IActionResult> DeleteGameFromCart([FromQuery] string gid, [FromQuery] string uid)
        {
            if (string.IsNullOrEmpty(gid) || string.IsNullOrEmpty(uid))
                return BadRequest("Game ID và User ID không được để trống.");

            await _gameService.DeleteCard(gid, uid);
            return Ok("Game đã được xóa khỏi giỏ hàng.");
        }

        // Xóa game khỏi giỏ hàng trong hồ sơ người dùng
        [HttpDelete("DeleteGameFromProfile")]
        public async Task<IActionResult> DeleteGameFromProfile([FromQuery] string gid, [FromQuery] string uid)
        {
            if (string.IsNullOrEmpty(gid) || string.IsNullOrEmpty(uid))
                return BadRequest("Game ID và User ID không được để trống.");

            await _profileService.DeleteCard(gid, uid);
            return Ok("Game đã được xóa khỏi giỏ hàng trong hồ sơ người dùng.");
        }
        [HttpGet("GetProfileByUsername/{username}")]
        public async Task<ActionResult<Profile>> GetProfileByUsername(string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest("Username không được để trống.");

            var profile = await _profileService.GetProfileByUsername(username);

            if (profile == null)
                return NotFound("Không tìm thấy hồ sơ người dùng.");

            return Ok(profile);
        }
        // Cập nhật hồ sơ người dùng
        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile([FromBody] Profile item)
        {
            if (item == null || string.IsNullOrEmpty(item.Username))
                return BadRequest("Dữ liệu hồ sơ không hợp lệ.");

            var existingProfile = await _profileService.GetProfileByUsername(item.Username);
            if (existingProfile == null)
                return NotFound("Không tìm thấy hồ sơ người dùng.");

            await _profileService.UpdateProfile(item);
            return Ok("Hồ sơ người dùng đã được cập nhật.");
        }
    }
}
