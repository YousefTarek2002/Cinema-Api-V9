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
    [Authorize] // أي مستخدم مسجل الدخول
    public class ActorsApiController : ControllerBase
    {
        private readonly IActorRepository _actorRepository;
        private readonly IImageService _imageService;

        public ActorsApiController(IActorRepository actorRepository, IImageService imageService)
        {
            _actorRepository = actorRepository;
            _imageService = imageService;
        }

        // GET: api/actors?search=tom
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var actors = (await _actorRepository.GetAsync()).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                actors = actors.Where(a => a.FullName.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));

            return Ok(new { success = true, data = actors.ToList() });
        }

        // GET: api/actors/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetOne(int id)
        {
            var actor = await _actorRepository.GetOneAsync(a => a.Id == id);
            if (actor == null)
                return NotFound(new { success = false, message = "Actor not found" });

            return Ok(new { success = true, data = actor });
        }

        // POST: api/actors
        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create([FromForm] Actor actor, [FromForm] IFormFile? img)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState });

            actor.ImgUrl = await _imageService.UploadAsync(img, "actors");
            actor.CreatedAt = DateTime.UtcNow;

            await _actorRepository.CreateAsync(actor);

            return Ok(new { success = true, message = "Actor created successfully", data = actor });
        }

        // PUT: api/actors/5
        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Update(int id, [FromForm] Actor actor, [FromForm] IFormFile? img)
        {
            if (id != actor.Id)
                return BadRequest(new { success = false, message = "ID mismatch" });

            var actorInDb = await _actorRepository.GetOneAsync(a => a.Id == id);
            if (actorInDb == null)
                return NotFound(new { success = false, message = "Actor not found" });

            actorInDb.FullName = actor.FullName;
            actorInDb.Bio = actor.Bio;
            actorInDb.UpdatedAt = DateTime.UtcNow;

            actorInDb.ImgUrl = await _imageService.UploadAsync(img, "actors", actorInDb.ImgUrl);

            await _actorRepository.UpdateAsync(actorInDb);

            return Ok(new { success = true, message = "Actor updated successfully", data = actorInDb });
        }

        // DELETE: api/actors/5
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id)
        {
            var actor = await _actorRepository.GetOneAsync(a => a.Id == id);
            if (actor == null)
                return NotFound(new { success = false, message = "Actor not found" });

            await _imageService.DeleteAsync(actor.ImgUrl, "actors");
            await _actorRepository.DeleteAsync(id);

            return Ok(new { success = true, message = "Actor deleted successfully" });
        }
    }
}
