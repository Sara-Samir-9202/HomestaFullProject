using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Infrastructure.Repositories
{
    internal class ProductRepository : GenericRepository<Product> , IProductRepository
    {
        public ProductRepository(HomeFinishDbContext context) : base(context)
        {


        }
        public async Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int SubCategoryId)
        {
            return await _context.Products
               .Where(p => p.SubCategoryId == SubCategoryId)
               .ToListAsync();
        }
    }
}
