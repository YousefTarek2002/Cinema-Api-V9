using Cinema_Api_V9.Repositories.IRepositories;

public interface IUnitOfWork
{
    IActorRepository Actor { get; }
    IMovieRepository Movie { get; }
    ICategoryRepository Category { get; }
    ICinemaaRepository Cinema { get; }

    Task SaveAsync();
}
