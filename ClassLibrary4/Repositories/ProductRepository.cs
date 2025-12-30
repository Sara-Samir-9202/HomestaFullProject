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
            return await _context.Products
                .Include(p => p.Colors)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int SubCategoryId)
        {
            return await _context.Products
               .Where(p => p.SubCategoryId == SubCategoryId)
               .ToListAsync();
        }
        public async Task<List<Product>> GetAllWithColorsAsync()
        {
            return await _context.Products
                .Include(p => p.Colors)
                .ToListAsync();
        }

    }
}
