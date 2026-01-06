using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ICartRepository
    {
   Task ClearCartAsync(string userId);
   
        Task CreateCartAsync(string userId);
        Task<Cart> GetCartByUserIdAsync(string userId);
        Task<Cart> GetCartWithItemsAsync(string userId);
        Task<Cart> GetActiveCartByUserIdAsync(string userId);
        Task<Cart> GetByIdAsync(int cartId);
        Task<IEnumerable<Cart>> GetAllAsync();
        Task<bool> CartExistsAsync(string userId);
        Task AddAsync(Cart cart);
        void Update(Cart cart); 
        void Delete(Cart cart);
        Task<bool> DeleteCartAsync(int cartId, string userId);
        Task<int> GetCartItemsCountAsync(int cartId);
        Task SaveAsync();
        Task GetUserCart(string userId);
    }
}
