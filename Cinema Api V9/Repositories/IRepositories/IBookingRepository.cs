using Cinema_Api_V9.Models;

namespace Cinema_Api_V9.Repositories.IRepositories
{
    public interface IBookingRepository
    {
        Task<Booking> CreateAsync(Booking booking);
        Task<Booking> UpdateAsync(Booking booking);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<Booking?> GetOneAsync(int id);
        Task<IEnumerable<Booking>> GetUserBookingsAsync(string userId);
        Task<bool> MovieExistsAsync(int movieId);
        Task<decimal> CalculateTotalPriceAsync(int movieId, int quantity);
        Task<bool> SaveAsync();
    }
}
