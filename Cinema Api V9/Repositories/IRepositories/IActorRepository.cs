using Cinema_Api_V9.Models;

namespace Cinema_Api_V9.Repositories.IRepositories
{
    public interface IActorRepository : IRepository<Actor>
    {
        IQueryable<Actor> GetAllWithMovies();
    }
}
