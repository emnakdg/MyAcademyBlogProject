using Blogy.DataAccess.Repositories.GenericRepository;
using Blogy.Entity.Entities;

namespace Blogy.DataAccess.Repositories.BlogRepositories
{
    public interface IBlogRepository : IGenericRepository<Blog>
    {
        Task<List<Blog>> GetBlogsWithCategoriesAsync();

        Task<List<Blog>> GetLast3BlogsAsync();
    }
}
