using BussinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GameCategory_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("GetAllCategories")]
        public async Task<IEnumerable<Category>> GetListAllCategory()
        {
            return await _categoryService.GetListAllCategory();
        }

        [HttpGet("GetCategoryByID/{id}")]
        public async Task<IActionResult> GetCategoryById(string id)
        {
            var category = await _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpGet("GetCategoriesByGameID/{id}")]
        public async Task<IEnumerable<Category>> GetCategoriesByGameId(string id)
        {
            return await _categoryService.GetCategoriesByGameId(id);
        }
    }
}
