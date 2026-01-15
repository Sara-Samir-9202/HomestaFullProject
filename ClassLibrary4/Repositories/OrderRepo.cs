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
                    .IgnoreQueryFilters()
                    .Where(o => o.UserId == userId && !o.IsDeleted)
                         .Include(o => o.OrderItems)
                         .ThenInclude(oi => oi.Product)
                         .ThenInclude(p => p.ProductImage)
                         .ToListAsync();
        }
        public async Task<Order?> GetOrderDetailsAsync(int orderId, string userId)
        {
            return await _context.Orders
                            .IgnoreQueryFilters()
                            .Where(o => o.OrderId == orderId && o.UserId == userId && !o.IsDeleted)
                             .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                             .ThenInclude(p => p.ProductImage)
                            .FirstOrDefaultAsync();
        }
        public async Task<Order?> GetOrderDetailsAsync(int orderId, string userId, bool isAdminOrSeller = false)
        {
            var query = _context.Orders
                .IgnoreQueryFilters()
                .Where(o => o.OrderId == orderId && !o.IsDeleted);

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
                .IgnoreQueryFilters()
                .Where(o => o.OrderId == id && !o.IsDeleted)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync();
        }
        public async Task<Order?> GetPendingOrderByUserIdAsync(string userId)
        {
            return await _context.Orders
             .Where(o => o.UserId == userId
                      && o.Status == OrderStatus.Pending
                      && !o.IsDeleted)
             .Include(o => o.OrderItems)
             .OrderByDescending(o => o.OrderDate)
             .FirstOrDefaultAsync();
        }
        public async Task<List<Order>> GetOrdersByStoreIdAsync(int storeId)
        {
            return await _context.Orders
                 .IgnoreQueryFilters()
                 .Where(o => !o.IsDeleted)
                   .Include(o => o.OrderItems)
                   .ThenInclude(oi => oi.Product)
                   .ThenInclude(p => p.Store)
                   .Where(o => o.OrderItems
                       .Any(oi => oi.Product != null && oi.Product.StoreId == storeId))
                      .ToListAsync();
        }
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                 .IgnoreQueryFilters()
                 .Where(o => !o.IsDeleted)
                   .Include(o => o.OrderItems)
                   .ThenInclude(oi => oi.Product)
                   .ThenInclude(p => p.Store)
                   .ToListAsync();
        }
        public async Task<Order?> GetOrderByOrderItemId(int cartItemId)
        {
            return await _context.OrderItems
               .Include(oi => oi.Order)
                   .ThenInclude(o => o.OrderItems)
                   .ThenInclude(oi => oi.Product)
                   .ThenInclude(p => p.ProductImage)
               .Where(oi => oi.OrderItemId == cartItemId
                         && !oi.Order.IsDeleted)
               .Select(oi => oi.Order)
               .FirstOrDefaultAsync();
        }
        public async Task<bool> DeleteAsync(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderId == orderId && !o.IsDeleted);

            if (order == null)
                return false;

            order.IsDeleted = true;
            order.DeletedAt = DateTime.UtcNow;

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}