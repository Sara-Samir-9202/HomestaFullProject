using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IStoreProductRepository : IGenericRepository<StoreProduct>
    {
        Task<IEnumerable<StoreProduct>> GetProductsByStoreIdAsync(int storeId);
        Task<IEnumerable<StoreProduct>> GetStoresByProductIdAsync(int productId);
        Task<StoreProduct?> GetStoreProductAsync(int storeId, int productId);
    }
}