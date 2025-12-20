using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class CartItemsRepository : GenericRepository<CartItem>, ICartItemRepository
    {
        public CartItemsRepository(HomeFinishDbContext context) : base(context) { }

        // جلب عنصر العربة بالـ ID مع التفاصيل
        public async Task<CartItem?> GetCartItemByIdAsync(int cartItemId)
        {
            return await _context.CartItem
                .Include(ci => ci.StoreProduct!)
                    .ThenInclude(sp => sp.Product!)
                        .ThenInclude(p => p.ProductImage!)
                .Include(ci => ci.StoreProduct!)
                    .ThenInclude(sp => sp.Store!)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);
        }

        // جلب عنصر العربة بواسطة المنتج
        public async Task<CartItem?> GetCartItemByProductAsync(int cartId, int storeProductId)
        {
            return await _context.CartItem
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.StoreProductId == storeProductId);
        }

        // جلب كل العناصر لعربة معينة
        public async Task<List<CartItem>> GetCartItemsByCartIdAsync(int cartId)
        {
            return await _context.CartItem
                .Include(ci => ci.StoreProduct!)
                    .ThenInclude(sp => sp.Product!)
                .Include(ci => ci.StoreProduct!)
                    .ThenInclude(sp => sp.Store!)
                .Where(ci => ci.CartId == cartId)
                .ToListAsync();
        }

        // حذف عنصر من العربة
        public async Task<bool> RemoveCartItemAsync(int cartItemId)
        {
            var cartItem = await _context.CartItem.FindAsync(cartItemId);
            if (cartItem == null) return false;

            _context.CartItem.Remove(cartItem);
            return true;
        }

        // إضافة عنصر جديد
        public async Task AddCartItemAsync(CartItem newItem)
        {
            await _context.CartItem.AddAsync(newItem);
        }

        // تحديث عنصر موجود
        public Task UpdateCartItemAsync(CartItem existingItem)
        {
            _context.CartItem.Update(existingItem);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(CartItem item)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RemoveAsync(int cartItemId)
        {
            throw new NotImplementedException();
        }
    }
}
