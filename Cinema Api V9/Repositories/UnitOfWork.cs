using Cinema_Api_V9.Data;
using Cinema_Api_V9.Repositories;
using Cinema_Api_V9.Repositories.IRepositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    public IActorRepository Actor { get; }
    public IMovieRepository Movie { get; }
    public ICinemaaRepository Cinema { get; }
    public ICategoryRepository Category { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Actor = new ActorRepository(_context);
        Movie = new MovieRepository(_context);
        Cinema = new CinemaaRepository(_context);
        Category = new CategoryRepository(_context);
    }

    public async Task SaveAsync() => await _context.SaveChangesAsync();
}
