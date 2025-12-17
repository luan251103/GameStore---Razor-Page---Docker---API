using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;

namespace Wishlist_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _service;

        public WishlistController(IWishlistService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserWishlist(string item)
        {
            return Ok(await _service.GetUserWishlist(item));
        }
        [HttpPut]
        public async Task<IActionResult> UpdateWishlist(string item, string item2)
        {
            await _service.UpdateWishlist(item, item2);
            return Ok(new { message = "Wishlist updated successfully!" });
        }
    }
}
