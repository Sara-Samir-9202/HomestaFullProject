using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem> GetCartItemByIdAsync(int cartItemId);
        Task<CartItem> GetCartItemByProductAsync(int cartId, int productId);

        Task<List<CartItem>> GetCartItemsByCartIdAsync(int cartId);
        Task AddAsync(CartItem item);
        Task UpdateAsync(CartItem item);
        Task<bool> RemoveAsync(int cartItemId);
        void Remove(CartItem item);
       Task<int> GetCartItemsCountAsync(int cartId);
        Task<bool> ProductExistsInCartAsync(int cartId, int productId);
        Task SaveAsync();
        Task<CartItem?> GetCartItemAsync(int cartId,int productId,int colorId);
  }
}
