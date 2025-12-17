using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;

namespace AdminProfileManegement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminProfileManegementController : ControllerBase
    {

        private readonly IAdminProfileManegementService _adminProfileManegementService;

        public AdminProfileManegementController(IAdminProfileManegementService adminProfileManegementService)
        {
            _adminProfileManegementService = adminProfileManegementService;
        }

        // GET: api/AdminProfileManegement
        [HttpGet("GetAllProfiles")]
        public async Task<ActionResult<IEnumerable<Profile>>> GetAllProfiles()
        {
            var result = await _adminProfileManegementService.GetListAllProfile();
            return Ok(result);
        }


        // GET: api/AdminProfileManegement/sellers
        [HttpGet("GetAllSellers")]
        public async Task<ActionResult<IEnumerable<Profile>>> GetAllSellers()
        {
            var result = await _adminProfileManegementService.GetSellerAll();
            return Ok(result);
        }


        // GET: api/AdminProfileManegement/{id}
        [HttpGet("GetProfileByName/{Name}")]
        public async Task<ActionResult<Profile>> GetProfileByName(string Name)
        {
            var result = await _adminProfileManegementService.GetProfileByUserId(Name);
            if (result == null) return NotFound();
            return Ok(result);
        }



        // GET: api/AdminProfileManegement/deleted-sellers
        [HttpGet("GetDeletedSellers")]
        public async Task<ActionResult<IEnumerable<Profile>>> GetDeletedSellers()
        {
            var result = await _adminProfileManegementService.GetDeleteSeller();
            return Ok(result);
        }




        // DELETE (Disable/Enable toggle): api/AdminProfileManegement/{id}
        [HttpDelete("ToggleProfileStatus/{Name}")]
        public async Task<IActionResult> ToggleProfileStatus(string Name)
        {
            await _adminProfileManegementService.DeleteProfile(Name);
            return NoContent();
        }



    }
}
