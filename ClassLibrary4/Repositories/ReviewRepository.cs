using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Shared.Repositories;



namespace HomeFinish.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        protected readonly HomeFinishDbContext _context;
        protected readonly DbSet<Review> _dbSet;

        public ReviewRepository(HomeFinishDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Review>();
        }


        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _dbSet
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .Where(r => !r.IsDeleted && 
                           r.Product != null && 
                           r.Product.Category != null && 
                           r.Product.SubCategory != null)
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .FirstOrDefaultAsync(r => r.ReviewId == id && 
                                        !r.IsDeleted && 
                                        r.Product != null && 
                                        r.Product.Category != null && 
                                        r.Product.SubCategory != null);
        }

        public async Task AddAsync(Review entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(Review entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(Review entity)
        {
            if (entity.IsDeleted)
                return;

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;

            _dbSet.Update(entity);
        }


        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<Review?> GetByIdWithIncludesAsync(int id)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .Include(r => r.Store)
                .FirstOrDefaultAsync(r => r.ReviewId == id && 
                                        !r.IsDeleted && 
                                        r.Product != null && 
                                        r.Product.Category != null && 
                                        r.Product.SubCategory != null);
        }

        public async Task<IEnumerable<Review>> GetAllWithIncludesAsync()
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .Include(r => r.Store)
                .Where(r => !r.IsDeleted && 
                           r.Product != null && 
                           r.Product.Category != null && 
                           r.Product.SubCategory != null)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .Include(r => r.Store)
                .Where(r => r.ProductId == productId && 
                           !r.IsDeleted && 
                           r.Product != null && 
                           r.Product.Category != null && 
                           r.Product.SubCategory != null)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByStoreIdAsync(int storeId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .Include(r => r.Store)
                .Where(r => r.StoreId == storeId && 
                           !r.IsDeleted && 
                           r.Product != null && 
                           r.Product.Category != null && 
                           r.Product.SubCategory != null)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.Category)
                .Include(r => r.Product)
                    .ThenInclude(p => p.SubCategory)
                .Include(r => r.Store)
                .Where(r => r.UserId == userId && 
                           !r.IsDeleted && 
                           r.Product != null && 
                           r.Product.Category != null && 
                           r.Product.SubCategory != null)
                .ToListAsync();
        }


    }
}
