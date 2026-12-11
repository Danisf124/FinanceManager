using FinanceManager.Data;
using FinanceManager.Models;
using FinanceManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // api/category
        [HttpGet]
        public ActionResult<List<CategoryDto>> GetCategories()
        {
            var categories = _categoryService.GetCategories();
            if(categories.Count == 0)
            {
                return Ok(categories);
            }
            return categories;
        }

        // api/category/{id}
        [HttpGet("{id}")]
        public ActionResult<CategoryDto> GetCategory(int categoryId)
        {
            var category = _categoryService.GetCategory(categoryId);
            if(category == null)
                return NotFound();
            return category;
        }

        // api/category
        [HttpPost]
        public IActionResult AddCategory(CreateCategoryDto category)
        {
            var created = _categoryService.AddCategory(category);
            return CreatedAtAction(nameof(GetCategory), new { id = created }, created);  
        }
    }
}