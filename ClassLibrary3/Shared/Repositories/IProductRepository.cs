using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsBySubCategoryIdAsync(int SubCategoryId);
        public Task<Product> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllWithColorsAsync();


    }
}
