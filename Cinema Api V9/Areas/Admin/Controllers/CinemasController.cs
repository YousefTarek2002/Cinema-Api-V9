using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Cinema_Api_V9.Services.IServices;
using Cinema_Api_V9.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Api_V9.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // يجب تسجيل الدخول
    public class CinemasApiController : ControllerBase
    {
        private readonly ICinemaaRepository _cinemaRepository;
        private readonly IImageService _imageService;

        public CinemasApiController(ICinemaaRepository cinemaRepository, IImageService imageService)
        {
            _cinemaRepository = cinemaRepository;
            _imageService = imageService;
        }

        // GET: api/cinemas
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var cinemas = (await _cinemaRepository.GetAsync()).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                cinemas = cinemas.Where(c =>
                    c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (c.Location != null && c.Location.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            return Ok(new { success = true, data = cinemas.ToList() });
        }

        // GET: api/cinemas/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetOne(int id)
        {
            var cinema = await _cinemaRepository.GetOneAsync(c => c.Id == id);
            if (cinema == null)
                return NotFound(new { success = false, message = "Cinema not found" });

            return Ok(new { success = true, data = cinema });
        }

        // POST: api/cinemas
        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create([FromForm] Cinema cinema, [FromForm] IFormFile? img)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState });

            cinema.ImgUrl = await _imageService.UploadAsync(img, "cinemas");
            cinema.CreatedAt = DateTime.UtcNow;

            await _cinemaRepository.CreateAsync(cinema);
            return Ok(new { success = true, message = "Cinema created successfully", data = cinema });
        }

        // PUT / DELETE similar to MoviesApiController with Roles
    }
}
