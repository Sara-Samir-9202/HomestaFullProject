using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface IOrderRepo : IGenericRepository<Order>
    {
        Task<List<Order>> GetAllByUserIdAsync(string userId);
        Task<Order?> GetOrderDetailsAsync(int id, string userId);
        Task<Order?> GetOrderByIdAsync(int id);


    }
}
