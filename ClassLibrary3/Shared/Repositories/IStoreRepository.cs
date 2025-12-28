
using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IStoreRepository : IGenericRepository<Store>
    {
        Task<Store> GetByIdAsync(int? storeId);
        Task<Store?> GetStoreWithProducts(int id);
        Task<IEnumerable<Store>> GetStoresBySellerId(string sellerId);
    }
}
