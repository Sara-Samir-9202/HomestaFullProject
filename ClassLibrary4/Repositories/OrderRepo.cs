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
            return await _context.Orders
                         .Include(o => o.OrderItems)
                         .ThenInclude(oi => oi.Product)
                         .ThenInclude(p => p.ProductImage)
                         .Where(o => o.UserId == userId)
                         .ToListAsync();
        }
        public async Task<Order?> GetOrderDetailsAsync(int orderId, string userId)
        {
            return await _context.Orders
                            .Where(o => o.OrderId == orderId && o.UserId == userId)
                             .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                             .ThenInclude(p => p.ProductImage)
                            .FirstOrDefaultAsync();
        }
        public async Task<Order?> GetOrderDetailsAsync(int orderId, string userId, bool isAdminOrSeller = false)
        {
            var query = _context.Orders
                .Where(o => o.OrderId == orderId);

            // Only filter by userId if not admin/seller
            if (!isAdminOrSeller)
            {
                query = query.Where(o => o.UserId == userId);
            }

            return await query
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.ProductImage)
                .FirstOrDefaultAsync();
        }
        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }
        public async Task<Order?> GetPendingOrderByUserIdAsync(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId && o.Status == OrderStatus.Pending)
                .OrderByDescending(o => o.OrderDate)
                .FirstOrDefaultAsync();
        }
        public async Task<List<Order>> GetOrdersByStoreIdAsync(int storeId)
        {
            return await _context.Orders
                   .Include(o => o.OrderItems)
                   .ThenInclude(oi => oi.Product)
                   .ThenInclude(p => p.Store)
                   .Where(o => o.OrderItems
                       .Any(oi => oi.Product.StoreId == storeId))
                      .ToListAsync();
        }
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                   .Include(o => o.OrderItems)
                   .ThenInclude(oi => oi.Product)
                   .ThenInclude(p => p.Store)
                   .ToListAsync();
        }
        public async Task<Order?> GetOrderByOrderItemId(int cartItemId)
        {
            return await _context.OrderItems
                   .Where(oi => oi.OrderItemId == cartItemId)
                   .Include(oi=>oi.Order)
                   .ThenInclude(oi=>oi.OrderItems)
                   .ThenInclude(oi=>oi.Product)
                   .ThenInclude(oi=>oi.ProductImage)
                   .Select(oi=>oi.Order)
                   .FirstOrDefaultAsync();
        }



    }
}
