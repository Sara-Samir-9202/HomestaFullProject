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
        public async Task<List<Product>> GetAllWithColorsAsync()
        {
            return await _context.Products
                .Include(p => p.Colors)
                .ToListAsync();
        }
        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Colors)
                .Include(p => p.ProductImage)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int SubCategoryId)
        {
            return await _context.Products
               .Where(p => p.SubCategoryId == SubCategoryId)
               .ToListAsync();
        }


        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.SubCategory)
                .Where(p => p.SubCategory.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
        {
            return await _context.Products
                .Where(p =>
                    p.Name.Contains(searchTerm) ||
                    p.Description.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<bool> IsProductAvailableAsync(int productId, int quantity)
        {
            var product = await _context.Products
                .Where(p => p.ProductId == productId)
                .Select(p => p.Quantity)
                .FirstOrDefaultAsync();

            return product >= quantity;
        }

        public async Task<bool> ExistsAsync(int productId)
        {
            return await _context.Products
                .AnyAsync(p => p.ProductId == productId);
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null)
                throw new Exception("Product not found");

            product.Quantity -= quantity;

            if (product.Quantity < 0)
                product.Quantity = 0;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
    }
}
