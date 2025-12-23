using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;


namespace HomeFinish.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(HomeFinishDbContext context) : base(context)
        { }
        public async Task<List<Category>> SearchAsync(string keyword)
        {
            return await _context.Categories
                .Where(c => c.Name.Contains(keyword))
                .ToListAsync();
        }
        public async Task<Category> GetCategoryBySubCategoryIdAsync(int subCategoryId)
        {
            return await _context.Categories
             .Include(c => c.SubCategories) 
                .Where(c => c.SubCategories.Any(sc => sc.SubCategoryId == subCategoryId))
                .FirstOrDefaultAsync();
        }

    }
}
    

