using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetCartItemByIdAsync(int cartItemId);
        Task<CartItem?> GetCartItemByProductAsync(int cartId, int storeProductId);
        Task<List<CartItem>> GetCartItemsByCartIdAsync(int cartId);

        Task AddAsync(CartItem item);
        Task UpdateAsync(CartItem item);
        Task<bool> RemoveAsync(int cartItemId);

        Task SaveAsync();
    }
}
