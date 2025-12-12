using HomeFinish.Domain.Entities;
using HomeFinish.DataAccess;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;


namespace HomeFinish.Infrastructure.Repositories
{
    public class OrderRepo : GenericRepository<Order>,IOrderRepo
    {
        public OrderRepo(HomeFinishDbContext context) : base(context)
        {
            
        }
        public async Task<List<Order>> GetAllByUserIdAsync(string userId)
        {
            return await _context.Orders.Where(o => o.UserId == userId)
                         .Include(o => o.OrderItems)
                         .ToListAsync();
        }
        public async Task<Order?> GetOrderDetailsAsync(int orderId, string userId)
        {
            return await _context.Orders
                            .Where(o => o.OrderId == orderId && o.UserId == userId)
                             .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                             .ThenInclude(sp => sp.Product)
                            .FirstOrDefaultAsync();
        }
        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(sp => sp.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }
        



    }
}
