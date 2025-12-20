using HomeFinish.Domain.Entities;


namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> SearchAsync(string keyword);
        Task<Category> GetCategoryBySubCategoryIdAsync(int SubCategoryId);

    }

}