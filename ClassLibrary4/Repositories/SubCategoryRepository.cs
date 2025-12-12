using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Shared.Repositories;





namespace HomeFinish.Infrastructure.Repositories
{
    public class SubCategoryRepository : GenericRepository<SubCategory> , ISubCategoryRepository
    {

    
        public SubCategoryRepository(HomeFinishDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<SubCategory>> GetSubCategoryByCategoryIdAsync(int CategoryId)
        {
            return await _context.SubCategories
               .Where(sc => sc.CategoryId == CategoryId)
               .ToListAsync();
        }

        
    }
}
