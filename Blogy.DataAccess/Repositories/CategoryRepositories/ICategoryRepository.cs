using Blogy.DataAccess.Repositories.GenericRepository;
using Blogy.Entity.Entities;

namespace Blogy.DataAccess.Repositories.CategoryRepositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> GetCategoriesWithBlogsAsync();
    }
}
