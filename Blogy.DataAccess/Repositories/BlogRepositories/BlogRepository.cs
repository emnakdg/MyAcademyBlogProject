using Blogy.DataAccess.Context;
using Blogy.DataAccess.Repositories.GenericRepository;
using Blogy.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blogy.DataAccess.Repositories.BlogRepositories
{
    public class BlogRepository : GenericRepository<Blog>, IBlogRepository
    {
        public BlogRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Blog>> GetLast3BlogsAsync()
        {
            return await _table.OrderByDescending(b => b.Id).Take(3).ToListAsync();
        }

        async Task<List<Blog>> IBlogRepository.GetBlogsWithCategoriesAsync()
        {
            return await _table.Include(b => b.Category).ToListAsync();
        }
    }
}
