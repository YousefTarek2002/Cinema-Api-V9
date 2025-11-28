using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Cinema_Api_V9.Services.IServices;
using Cinema_Api_V9.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Api_V9.Areas.Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // أي مستخدم مسجل الدخول
    public class CategoriesApiController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IImageService _imageService;

        public CategoriesApiController(ICategoryRepository categoryRepository, IImageService imageService)
        {
            _categoryRepository = categoryRepository;
            _imageService = imageService;
        }

        // GET: api/categories?search=action&sortOrder=desc
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string sortOrder = "asc")
        {
            var categories = (await _categoryRepository.GetAsync()).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                categories = categories.Where(c =>
                    c.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));

            sortOrder = sortOrder?.ToLower() == "desc" ? "desc" : "asc";
            categories = sortOrder == "desc"
                ? categories.OrderByDescending(c => c.DisplayOrder)
                : categories.OrderBy(c => c.DisplayOrder);

            return Ok(new { success = true, data = categories.ToList() });
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetOne(int id)
        {
            var category = await _categoryRepository.GetOneAsync(c => c.Id == id);
            if (category == null)
                return NotFound(new { success = false, message = "Category not found" });

            return Ok(new { success = true, data = category });
        }

        // POST: api/categories
        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create([FromForm] Category category, [FromForm] IFormFile? img)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState });

            category.ImageUrl = await _imageService.UploadAsync(img, "categories");
            category.CreatedAt = DateTime.UtcNow;

            await _categoryRepository.CreateAsync(category);

            return Ok(new { success = true, message = "Category created successfully", data = category });
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Update(int id, [FromForm] Category category, [FromForm] IFormFile? img)
        {
            if (id != category.Id)
                return BadRequest(new { success = false, message = "ID mismatch" });

            var categoryInDb = await _categoryRepository.GetOneAsync(c => c.Id == id);
            if (categoryInDb == null)
                return NotFound(new { success = false, message = "Category not found" });

            categoryInDb.Name = category.Name;
            categoryInDb.Description = category.Description;
            categoryInDb.DisplayOrder = category.DisplayOrder;
            categoryInDb.UpdatedAt = DateTime.UtcNow;

            categoryInDb.ImageUrl = await _imageService.UploadAsync(img, "categories", categoryInDb.ImageUrl);

            await _categoryRepository.UpdateAsync(categoryInDb);

            return Ok(new { success = true, message = "Category updated successfully", data = categoryInDb });
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetOneAsync(c => c.Id == id);
            if (category == null)
                return NotFound(new { success = false, message = "Category not found" });

            await _imageService.DeleteAsync(category.ImageUrl, "categories");
            await _categoryRepository.DeleteAsync(id);

            return Ok(new { success = true, message = "Category deleted successfully" });
        }
    }
}
