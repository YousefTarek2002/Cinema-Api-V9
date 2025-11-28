using Cinema_Api_V9.Data;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Repositories.IRepositories;

namespace Cinema_Api_V9.Repositories
{
    public class CategoryRepository : Repository<Category> , ICategoryRepository
    { 
        public CategoryRepository(ApplicationDbContext context) : base(context) { }
    }
}
