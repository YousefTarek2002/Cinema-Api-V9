using Cinema_Api_V9.Data;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Api_V9.Repositories
{
    public class MovieRepository :  Repository<Movie> , IMovieRepository
    {
        private readonly ApplicationDbContext _context;
        public MovieRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Movie> GetFullMovies()
        {
            return _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor);
        }
    }
}
