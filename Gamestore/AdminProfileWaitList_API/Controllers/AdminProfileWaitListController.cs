using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AdminProfileWaitList_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminProfileWaitListController : ControllerBase
    {

        private readonly IAdminProfileWaitListService _adminProfileWaitListService;


        public AdminProfileWaitListController(IAdminProfileWaitListService result)
        {
            _adminProfileWaitListService = result;
        }


      


     
        // ✅ Lấy tất cả seller đang "Enable"
        [HttpGet("GetSellerAll")]
        public async Task<IActionResult> GetSellerAll()
        {
            var result = await _adminProfileWaitListService.GetSellerAll();
            return Ok(result);
        }

        // ✅ Lấy danh sách seller chờ duyệt (status == "Waiting")
        [HttpGet("GetSellerApproveAll")]
        public async Task<IActionResult> GetSellerApproveAll()
        {
            var result = await _adminProfileWaitListService.GetSellerApproveAll();
            return Ok(result);
        }

           [HttpPut("ApproveSeller/{username}")]
        public async Task<IActionResult> ApproveSeller(string username)
        {
            var result = await _adminProfileWaitListService.ApproveSeller(username);
            if (result == null) return NotFound();
            return Ok(result);
        }
   // ✅ Lấy danh sách seller đang bị Disable
        [HttpGet("GetDeleteSeller")]
        public async Task<IActionResult> GetDeleteSeller()
        {
            var result = await _adminProfileWaitListService.GetDeleteSeller();
            return Ok(result);
        }



    }
}
