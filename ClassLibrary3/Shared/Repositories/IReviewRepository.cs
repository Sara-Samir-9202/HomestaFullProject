using HomeFinish.Domain.Entities;


namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IReviewRepository: IGenericRepository<Review>
    {
        Task<Review?> GetByIdWithIncludesAsync(int id);

        Task<IEnumerable<Review>> GetAllWithIncludesAsync();
      
        Task<IEnumerable<Review>> GetByProductIdAsync(int productId);

        Task<IEnumerable<Review>> GetByStoreIdAsync(int storeId);
        
        Task<IEnumerable<Review>> GetByUserIdAsync(string userId);
       
    }
}
