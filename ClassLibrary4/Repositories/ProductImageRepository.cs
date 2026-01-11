using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;


namespace HomeFinish.Infrastructure.Repositories
{
    public class ProductImageRepository : IProductImageRepository
    {
        protected readonly HomeFinishDbContext _context;
        protected readonly DbSet<ProductImage> _dbSet;

        public ProductImageRepository(HomeFinishDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<ProductImage>();
        }

        public async Task AddAsync(ProductImage entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Delete(ProductImage entity)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            _dbSet.Update(entity);
        }

        public async Task<IEnumerable<ProductImage>> GetAllAsync()
        {
            return await _context.ProductImages
                .Where(pi => !pi.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<ProductImage>> GetAllImageAsync(Expression<Func<ProductImage, bool>> predicate)
        {
            return await _dbSet
                .Where(pi => !pi.IsDeleted)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<ProductImage> GetByIdAsync(int id)
        {
            return await _context.ProductImages
                .FirstOrDefaultAsync(pi => pi.ProductImageId == id && !pi.IsDeleted);
        }

        public void Update(ProductImage entity)
        {
            _dbSet.Update(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
