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
                .Where(r => !r.IsDeleted)
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _dbSet
                .FirstOrDefaultAsync(r => r.ReviewId == id && !r.IsDeleted);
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
                .Include(r => r.Store)
                .FirstOrDefaultAsync(r => r.ReviewId == id && !r.IsDeleted);
        }

        public async Task<IEnumerable<Review>> GetAllWithIncludesAsync()
        {
            return await _dbSet
                .Where(r => !r.IsDeleted)
                .Include(r => r.User)
                .Include(r => r.Product)
                .Include(r => r.Store)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
        {
            return await _dbSet
                .Where(r => r.ProductId == productId && !r.IsDeleted)
                .Include(r => r.User)
                .Include(r => r.Product)
                .Include(r => r.Store)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByStoreIdAsync(int storeId)
        {
            return await _dbSet
                .Where(r => r.StoreId == storeId && !r.IsDeleted)
                .Include(r => r.User)
                .Include(r => r.Product)
                .Include(r => r.Store)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Where(r => r.UserId == userId && !r.IsDeleted)
                .Include(r => r.User)
                .Include(r => r.Product)
                .Include(r => r.Store)
                .ToListAsync();
        }


    }
}
