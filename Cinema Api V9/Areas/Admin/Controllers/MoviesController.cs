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
    [Authorize] // أي مستخدم يجب أن يكون مصادق عليه
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IImageService _imageService;

        public MoviesController(IMovieRepository movieRepository, IImageService imageService)
        {
            _movieRepository = movieRepository;
            _imageService = imageService;
        }

        // GET: api/movies
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll([FromQuery] string? search)
        {
            var movies = _movieRepository.GetFullMovies().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                movies = movies.Where(m =>
                    m.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    m.Category.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    m.Cinema.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(new { success = true, data = movies.ToList() });
        }

        // GET: api/movies/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetOne(int id)
        {
            var movie = await _movieRepository.GetOneAsync(m => m.Id == id, includeProperties: "Category,Cinema");
            if (movie == null)
                return NotFound(new { success = false, message = "Movie not found" });

            return Ok(new { success = true, data = movie });
        }

        // POST: api/movies
        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create([FromForm] Movie movie, [FromForm] IFormFile? mainImg, [FromForm] List<IFormFile>? subImgs)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState });

            movie.MainImg = await _imageService.UploadAsync(mainImg, "movies/main");
            movie.SubImages = await _imageService.UploadMultipleAsync(subImgs, "movies/sub");
            movie.CreatedAt = DateTime.UtcNow;

            await _movieRepository.CreateAsync(movie);

            return Ok(new { success = true, message = "Movie created successfully", data = movie });
        }

        // PUT: api/movies/5
        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Update(int id, [FromForm] Movie movie, [FromForm] IFormFile? mainImg, [FromForm] List<IFormFile>? subImgs)
        {
            if (id != movie.Id)
                return BadRequest(new { success = false, message = "ID mismatch" });

            var movieInDb = await _movieRepository.GetOneAsync(m => m.Id == id);
            if (movieInDb == null)
                return NotFound(new { success = false, message = "Movie not found" });

            movieInDb.Name = movie.Name;
            movieInDb.Description = movie.Description;
            movieInDb.Price = movie.Price;
            movieInDb.Status = movie.Status;
            movieInDb.CategoryId = movie.CategoryId;
            movieInDb.CinemaId = movie.CinemaId;
            movieInDb.UpdatedAt = DateTime.UtcNow;

            movieInDb.MainImg = await _imageService.UploadAsync(mainImg, "movies/main", movieInDb.MainImg);
            movieInDb.SubImages = await _imageService.UploadMultipleAsync(subImgs, "movies/sub", movieInDb.SubImages);

            await _movieRepository.UpdateAsync(movieInDb);

            return Ok(new { success = true, message = "Movie updated successfully", data = movieInDb });
        }

        // DELETE: api/movies/5
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieRepository.GetOneAsync(m => m.Id == id);
            if (movie == null)
                return NotFound(new { success = false, message = "Movie not found" });

            await _imageService.DeleteAsync(movie.MainImg, "movies/main");
            await _imageService.DeleteMultipleAsync(movie.SubImages, "movies/sub");
            await _movieRepository.DeleteAsync(id);

            return Ok(new { success = true, message = "Movie deleted successfully" });
        }
    }
}
