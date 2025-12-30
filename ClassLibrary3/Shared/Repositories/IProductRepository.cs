using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllWithColorsAsync();

        Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int subCategoryId);

        Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> SearchAsync(string searchTerm);

        Task<bool> IsProductAvailableAsync(int productId, int quantity);
        Task<bool> ExistsAsync(int productId);
        Task UpdateStockAsync(int productId, int quantity);

    }
}
