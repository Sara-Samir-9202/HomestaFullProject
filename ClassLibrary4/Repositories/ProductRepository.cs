using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;


namespace HomeFinish.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(HomeFinishDbContext context) : base(context)
        {

        }
        public async Task<Product> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p=> p.ProductId == id);
            return product;
        }
        public async Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int SubCategoryId)
        {
            return await _context.Products
               .Where(p => p.SubCategoryId == SubCategoryId)
               .ToListAsync();
        }
    }
}
