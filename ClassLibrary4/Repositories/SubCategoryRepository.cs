using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Shared.Repositories;

namespace HomeFinish.Infrastructure.Repositories
{
    public class SubCategoryRepository : ISubCategoryRepository
    {
        protected readonly HomeFinishDbContext _context;
        protected readonly DbSet<SubCategory> _dbSet;

        public SubCategoryRepository(HomeFinishDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<SubCategory>();
        }

        public async Task AddAsync(SubCategory entity)
        {
            await _dbSet.AddAsync(entity);
        }


        public void Delete(SubCategory entity)
        {
            if (entity.IsDeleted)
                return;

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;

            if (entity.Products != null)
            {
                foreach (var product in entity.Products)
                {
                    if (!product.IsDeleted)
                    {
                        product.IsDeleted = true;
                        product.DeletedAt = DateTime.UtcNow;
                    }
                }
            }

            _dbSet.Update(entity);
        }

        public async Task<IEnumerable<SubCategory>> GetAllAsync()
        {
            return await _context.SubCategories
                .Where(sc => !sc.IsDeleted)
                .ToListAsync();
        }

        public async Task<SubCategory> GetByIdAsync(int id)
        {
            return await _context.SubCategories
                .Where(sc => sc.SubCategoryId == id && !sc.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<SubCategory>> GetSubCategoryByCategoryIdAsync(int categoryId)
        {
            return await _context.SubCategories
                .Where(sc => sc.CategoryId == categoryId && !sc.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<SubCategory>> GetSubCategoryByProductIdAsync(int productId)
        {
            return await _context.SubCategories
                .Include(sc => sc.Products)
                .Where(sc => !sc.IsDeleted &&
                             sc.Products.Any(p => p.ProductId == productId))
                .ToListAsync();
        }

        public void Update(SubCategory entity)
        {
            _dbSet.Update(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

