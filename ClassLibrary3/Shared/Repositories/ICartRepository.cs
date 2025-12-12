using HomeFinish.Domain.Entities;

namespace HomeFinish.Domain.Shared.Repositories
{
    public interface ICartRepository : IGenericRepository<Cart>
    {
        Task<Cart?> GetUserCart(string userId);
        Task ClearCart(string userId);
    }
}
