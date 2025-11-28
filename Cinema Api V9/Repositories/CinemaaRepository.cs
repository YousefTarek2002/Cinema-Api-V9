using Cinema_Api_V9.Data;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Api_V9.Repositories
{
    public class CinemaaRepository : Repository<Cinema> , ICinemaaRepository
    {
        private readonly ApplicationDbContext _context;
        public CinemaaRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Cinema> GetCinemasWithMovies()
        {
            return _context.Cinemas.Include(c => c.Movies);
        }


    }
}
