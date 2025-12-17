using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using Repository.Interfaces;

namespace Library_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly ILibraryService _service;

        public LibraryController(ILibraryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserLibrary(string item)
        {
            return Ok(await _service.GetUserLibrary(item));
        }
    }
}
