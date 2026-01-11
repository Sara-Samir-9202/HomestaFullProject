using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IOrderRepo : IGenericRepository<Order>
    {
        Task<List<Order>> GetAllByUserIdAsync(string userId);
        Task<Order?> GetOrderDetailsAsync(int id, string userId);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<List<Order>> GetOrdersByStoreIdAsync(int storeId);
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetPendingOrderByUserIdAsync(string userId);
        Task<Order?> GetOrderByOrderItemId(int cartItemId);
        Task<Order?> GetOrderDetailsAsync(int orderId, string userId, bool isAdminOrSeller = false);
        Task<bool> DeleteAsync(int orderId);


    }
}
