using Cinema_Api_V9.DTOs.Request;
using Cinema_Api_V9.DTOs.Response;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Cinema_Api_V9.Utilities;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Api_V9.Controllers.Api
{
    [ApiController]
    [Route("api/customer")]
    [Authorize] // العميل يجب أن يكون مصادق عليه
    public class CustomerBookingApiController : ControllerBase
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public CustomerBookingApiController(
            IMovieRepository movieRepository,
            IBookingRepository bookingRepository,
            IMapper mapper)
        {
            _movieRepository = movieRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        // GET api/customer/movies
        [HttpGet("movies")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _movieRepository.GetAsync();
            return Ok(new { success = true, data = movies });
        }

        // GET api/customer/movies/{id}
        [HttpGet("movies/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMovie(int id)
        {
            var movie = await _movieRepository.GetOneAsync(m => m.Id == id, includeProperties: "Category,Cinema");
            if (movie == null) return NotFound(new { success = false, message = "Movie not found" });
            return Ok(new { success = true, data = movie });
        }

        // POST api/customer/book
        [HttpPost("book")]
        public async Task<IActionResult> BookMovie([FromBody] CreateBookingDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(new { success = false, errors = ModelState });
            if (dto.Quantity <= 0) return BadRequest(new { success = false, message = "Quantity must be greater than zero" });

            var movie = await _movieRepository.GetOneAsync(m => m.Id == dto.MovieId);
            if (movie == null) return NotFound(new { success = false, message = "Movie not found" });

            //if (!string.IsNullOrEmpty(movie.Status) && !movie.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
            //    return BadRequest(new { success = false, message = "This movie is currently not available for booking." });

            var total = await _bookingRepository.CalculateTotalPriceAsync(dto.MovieId, dto.Quantity);
            if (total <= 0) return BadRequest(new { success = false, message = "Unable to calculate total price for this booking." });

            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (string.IsNullOrEmpty(userId)) return BadRequest(new { success = false, message = "User ID not found in token" });

            var booking = _mapper.Map<Booking>(dto);
            booking.UserId = userId;
            booking.TotalPrice = total;
            booking.Status = "Pending";
            booking.BookingDate = DateTime.UtcNow;

            await _bookingRepository.CreateAsync(booking);
            var result = _mapper.Map<BookingDto>(booking);

            return Ok(new { success = true, message = "Booking created successfully", data = result });
        }

        // GET api/customer/bookings (الحجوزات الخاصة بالمستخدم)
        [HttpGet("bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (string.IsNullOrEmpty(userId)) return BadRequest(new { success = false, message = "User ID not found in token" });

            var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
            var dto = bookings.Select(b => _mapper.Map<BookingDto>(b));

            return Ok(new { success = true, data = dto });
        }

        // GET api/customer/bookings/{userId} (Admin فقط)
        [HttpGet("bookings/{userId}")]
        [Authorize(Roles = $"{SD.ADMIN_ROLE},{SD.SUPER_ADMIN_ROLE}")]
        public async Task<IActionResult> GetBookingsForUser(string userId)
        {
            var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
            var dto = bookings.Select(b => _mapper.Map<BookingDto>(b));
            return Ok(new { success = true, data = dto });
        }

        // DELETE api/customer/booking/{id}
        [HttpDelete("booking/{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _bookingRepository.GetOneAsync(id);
            if (booking == null) return NotFound(new { success = false, message = "Booking not found" });

            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;

            if (booking.UserId != userId && !User.IsInRole(SD.ADMIN_ROLE) && !User.IsInRole(SD.SUPER_ADMIN_ROLE))
                return Forbid("You are not allowed to cancel this booking");

            if (booking.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { success = false, message = "Booking is already cancelled." });

            booking.Status = "Cancelled";
            await _bookingRepository.UpdateAsync(booking);

            return Ok(new { success = true, message = "Booking cancelled successfully" });
        }

        // GET api/customer/booking/{id}
        [HttpGet("booking/{id}")]
        public async Task<IActionResult> GetBooking(int id)
        {
            var booking = await _bookingRepository.GetOneAsync(id);
            if (booking == null) return NotFound(new { success = false, message = "Booking not found" });

            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;

            if (booking.UserId != userId && !User.IsInRole(SD.ADMIN_ROLE) && !User.IsInRole(SD.SUPER_ADMIN_ROLE))
                return Forbid("You are not allowed to view this booking");

            var dto = _mapper.Map<BookingDto>(booking);
            return Ok(new { success = true, data = dto });
        }
    }
}
