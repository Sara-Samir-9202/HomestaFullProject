using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        protected readonly HomeFinishDbContext _context;
        protected readonly DbSet<Product> _dbSet;

        public ProductRepository(HomeFinishDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Product>();
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p =>
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<Product>> GetAllWithColorsAsync()
        {
            return await _context.Products
                .Include(p => p.Colors)
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p =>
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted)
                .ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Colors)
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Include(p => p.ProductImage.Where(i => !i.IsDeleted))
                .Where(p =>
                    p.ProductId == id &&
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p =>
                    p.ProductId == id &&
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int subCategoryId)
        {
            return await _context.Products
                .Include(p => p.SubCategory)
                .Include(p => p.Category)
                .Where(p =>
                    p.SubCategoryId == subCategoryId &&
                    !p.IsDeleted &&
                    !p.SubCategory.IsDeleted &&
                    !p.Category.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p =>
                    p.CategoryId == categoryId &&
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p =>
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted &&
                    (p.Name.Contains(searchTerm) ||
                     p.Description.Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .AnyAsync(p =>
                    p.ProductId == productId &&
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted);
        }

        public async Task<bool> IsProductAvailableAsync(int productId, int quantity)
        {
            var productQty = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p =>
                    p.ProductId == productId &&
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted)
                .Select(p => p.Quantity)
                .FirstOrDefaultAsync();

            return productQty >= quantity;
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .FirstOrDefaultAsync(p =>
                    p.ProductId == productId &&
                    !p.IsDeleted &&
                    !p.Category.IsDeleted &&
                    !p.SubCategory.IsDeleted);

            if (product == null)
                throw new Exception("Product or its category/subcategory not found");

            product.Quantity = Math.Max(0, product.Quantity - quantity);
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task AddAsync(Product entity)
        {
            // تأكيد أن Category & SubCategory موجودين وغير محذوفين
            bool validRelation = await _context.Categories.AnyAsync(c =>
                    c.CategoryId == entity.CategoryId && !c.IsDeleted)
                && await _context.SubCategories.AnyAsync(sc =>
                    sc.SubCategoryId == entity.SubCategoryId && !sc.IsDeleted);

            if (!validRelation)
                throw new Exception("Category or SubCategory not found or deleted");

            await _dbSet.AddAsync(entity);
        }

        public void Update(Product entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(Product entity)
        {
            if (entity.IsDeleted)
                return;

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;

            if (entity.Reviews != null)
            {
                foreach (var review in entity.Reviews)
                {
                    if (!review.IsDeleted)
                    {
                        review.IsDeleted = true;
                        review.DeletedAt = DateTime.UtcNow;
                    }
                }
            }

            foreach (var img in entity.ProductImage)
            {
                img.IsDeleted = true;
                img.DeletedAt = DateTime.UtcNow;
            }


            _dbSet.Update(entity);
        }

    
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
