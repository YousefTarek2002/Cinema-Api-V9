using Cinema_Api_V9.Data;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Api_V9.Repositories
{
    public class ActorRepository : Repository<Actor> , IActorRepository
    {
        private readonly ApplicationDbContext _context;
        public ActorRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Actor> GetAllWithMovies()
        {
            return _context.Actors
                .Include(a => a.MovieActors)
                .ThenInclude(ma => ma.Movie);
        }
    }
}
