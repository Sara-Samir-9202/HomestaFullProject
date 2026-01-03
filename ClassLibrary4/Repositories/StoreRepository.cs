using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class StoreRepository : GenericRepository<Store>, IStoreRepository
    {
        public StoreRepository(HomeFinishDbContext context) : base(context) { }

        public async Task<Store> GetByIdAsync(int? storeId)
        {
            if (storeId == null)
                throw new ArgumentException("Store ID لا يمكن أن يكون null");

            var store = await _context.Stores
                .Include(s => s.Seller)
                .FirstOrDefaultAsync(s => s.StoreId == storeId);

            if (store == null)
                throw new Exception("المتجر غير موجود");

            return store;
        }

        // ===============================
        // جلب المتجر مع كل المنتجات، الألوان والصور
        // ===============================
        public async Task<Store> GetStoreWithProducts(int id)
        {
            var store = await _context.Stores
                .Include(s => s.Seller)
                .Include(s => s.Products)               // جلب المنتجات
                    .ThenInclude(p => p.Colors)        // جلب ألوان كل منتج
                .Include(s => s.Products)
                    .ThenInclude(p => p.ProductImage)  // جلب صور كل منتج
                .FirstOrDefaultAsync(s => s.StoreId == id);

            if (store == null)
                throw new Exception("المتجر غير موجود");

            return store;
        }

        public async Task<IEnumerable<Store>> GetStoresBySellerId(string sellerId)
        {
            return await _context.Stores
                .Include(s => s.Seller)
                .Where(s => s.SellerId == sellerId)
                .ToListAsync();
        }
    }
}
