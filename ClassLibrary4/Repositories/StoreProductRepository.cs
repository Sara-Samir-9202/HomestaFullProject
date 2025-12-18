using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class StoreProductRepository : GenericRepository<StoreProduct>, IStoreProductRepository
    {
        public StoreProductRepository(HomeFinishDbContext context) : base(context) { }

        public async Task<IEnumerable<StoreProduct>> GetProductsByStoreIdAsync(int storeId)
        {
            return await _context.StoreProducts
                .Include(sp => sp.Product)
                .Where(sp => sp.StoreId == storeId)
                .ToListAsync();
        }

        public async Task<IEnumerable<StoreProduct>> GetStoresByProductIdAsync(int productId)
        {
            return await _context.StoreProducts
                .Include(sp => sp.Store)
                .Where(sp => sp.ProductId == productId)
                .ToListAsync();
        }

        public async Task<StoreProduct?> GetStoreProductAsync(int storeId, int productId)
        {
            return await _context.StoreProducts
                .Include(sp => sp.Store)
                .Include(sp => sp.Product)
                .FirstOrDefaultAsync(sp => sp.StoreId == storeId && sp.ProductId == productId);
        }
    }
}