using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ISubCategoryRepository : IGenericRepository<SubCategory>
    {
        Task<IEnumerable<SubCategory>> GetSubCategoryByCategoryIdAsync(int CategoryId);
        Task<IEnumerable<SubCategory>> GetSubCategoryByProductIdAsync(int ProductId);
    }
   
}
