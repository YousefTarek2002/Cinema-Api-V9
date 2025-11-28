using Cinema_Api_V9.Data;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Api_V9.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Booking> CreateAsync(Booking booking)
        {
            await _db.Bookings.AddAsync(booking);
            await _db.SaveChangesAsync();
            return booking;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Bookings.FindAsync(id);
            if (entity == null) return false;

            _db.Bookings.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _db.Bookings
                .Include(b => b.Movie)
                .Include(b => b.User)
                .ToListAsync();
        }

        public async Task<Booking?> GetOneAsync(int id)
        {
            return await _db.Bookings
                .Include(b => b.Movie)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetUserBookingsAsync(string userId)
        {
            return await _db.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Movie)
                .Include(b => b.User)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<bool> MovieExistsAsync(int movieId)
        {
            return await _db.Movies.AnyAsync(m => m.Id == movieId);
        }

        public async Task<decimal> CalculateTotalPriceAsync(int movieId, int quantity)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == movieId);
            if (movie == null) return 0m;

            // assume Movie has Price decimal property
            return movie.Price * quantity;
        }

        public async Task<Booking> UpdateAsync(Booking booking)
        {
            _db.Bookings.Update(booking);
            await _db.SaveChangesAsync();
            return booking;
        }

        public async Task<bool> SaveAsync()
        {
            return (await _db.SaveChangesAsync()) >= 0;
        }
    }
}
