using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Entities;
using HomeFinish.DataAccess;



namespace HomeFinish.Infrastructure.Repositories
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(HomeFinishDbContext context) : base(context) { }

        public async Task<Cart?> GetUserCart(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.StoreProduct)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
        public async Task ClearCart(string userId)
        {
            var cart = await _context.Carts.Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);
            if (cart == null || !cart.CartItems.Any())
                return;
            _context.RemoveRange(cart.CartItems);
        }
    }

}
