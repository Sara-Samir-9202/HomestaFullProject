using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;


using HomeFinish.Domain.Shared.Repositories;

namespace HomeFinish.Infrastructure.Repositories
{
    public class StoreRepository : GenericRepository<Store>, IStoreRepository
    {
        public StoreRepository(HomeFinishDbContext context) : base(context) { }

        public async Task<Store?> GetStoreWithProducts(int id)
        {
            return await _context.Stores
                .Include(s => s.StoreProducts)
                .FirstOrDefaultAsync(s => s.StoreId == id);
        }
    }
}
