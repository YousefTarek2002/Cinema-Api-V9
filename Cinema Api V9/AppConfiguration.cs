using Cinema_Api_V9.Repositories;
using Cinema_Api_V9.Repositories.IRepositories;
using Cinema_Api_V9.Utilities.DBSeeder;

namespace Cinema_Api_V9
{
    public static class AppConfiguration
    {
        public static void Registerconfig(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IActorRepository, ActorRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICinemaaRepository, CinemaaRepository>();
            services.AddScoped<IMovieRepository, MovieRepository>();
            services.AddScoped<IDbInitializer, DbInitializer>();
        }
    }
}
