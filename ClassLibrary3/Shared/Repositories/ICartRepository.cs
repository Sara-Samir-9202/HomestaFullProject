using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartByUserIdAsync(string userId);
        Task<Cart?> GetCartWithItemsAsync(string userId);

        Task<bool> CartExistsAsync(string userId);

        Task ClearCartAsync(string userId);
        Task CreateCartAsync(string userId);

        Task<int> GetCartItemsCountAsync(int cartId);
        Task<Cart?> GetActiveCartByUserIdAsync(string userId);
        Task AddAsync(Cart cart);
    
        Task SaveAsync();
        Task GetUserCart(string userId);
   
    }
}
