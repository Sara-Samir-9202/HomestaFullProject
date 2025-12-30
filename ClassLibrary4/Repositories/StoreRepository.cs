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

        public async Task<Store> GetStoreWithProducts(int id)
        {
            return await _context.Stores
                .Include(s => s.Seller)
               // .Include(s => s.StoreProducts)
                .FirstOrDefaultAsync(s => s.StoreId == id);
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