using Cinema_Api_V9.Models;

namespace Cinema_Api_V9.Repositories.IRepositories
{
    public interface ICinemaaRepository : IRepository<Cinema>
    {
        IQueryable<Cinema> GetCinemasWithMovies();
    }

}
