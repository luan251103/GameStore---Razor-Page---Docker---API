using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using Rate_API.DTO;
using Repository.Interfaces;

namespace Rate_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RateController : ControllerBase
    {
        private readonly IRateService _service;

        public RateController(IRateService service)
        {
            _service = service;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllFeedback()
        {
            return Ok(await _service.GetAllFeedback());
        }

        [HttpGet("one")]
        public async Task<IActionResult> GetSpecificOne(string id, string gid)
        {
            return Ok(await _service.GetSpecificOne(id, gid));
        }

        [HttpPost]
        public async Task<IActionResult> AddFeedback(AddFeedbackRequest item, string item2)
        {
            var feedback = new Feedback()
            {
                Username = item.Username,
                Gid = item.Gid,
                Feedback1 = item.Feedback1,
                Rate = item.Rate,
                Status = item.Status,
                Date = item.Date
            };
            var result = await _service.AddFeedback(feedback, item2);
            if (!result)
            {
                return Conflict(new { message = "Feedback already exists." });
            }
            return Ok( new { message = "Feedback added successfully!" });
        }
        [HttpPut]
        public async Task<IActionResult> UpdateFeedback(UpdateFeedbackRequest item)
        {
            var feedback = new Feedback()
            {
                Username = item.Username,
                Gid = item.Gid,
                Feedback1 = item.Feedback1,
                Rate = item.Rate,
                Status = item.Status,
                Date = item.Date
            };
            await _service.UpdateFeedback(feedback);
            return Ok(new { message = "Feedback updated successfully!" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteSpecificOne(string id, string gid)
        {
            await _service.DeleteSpecificOne(id, gid);
            return Ok(new { message = "Feedback deleted successfully!" });
        }

        [HttpGet("from-game")]
        public async Task<IActionResult> GetAllFeedbackOfSpecificGame(string gid)
        {
            return Ok(await _service.GetAllFeedbackOfSpecificGame(gid));
        }
    }
}
