using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly HomeFinishDbContext _context;

        public CartItemRepository(HomeFinishDbContext context)
        {
            _context = context;
        }

        // جلب عنصر العربة بالـ ID مع كل التفاصيل
        public async Task<CartItem?> GetCartItemByIdAsync(int cartItemId)
        {
            return await _context.CartItem
                .Include(ci => ci.Cart)
                .Include(ci => ci.Color)
                .Include(ci => ci.Product)
                    .ThenInclude(p => p.ProductImage)
                .Include(ci => ci.Product)
                    .ThenInclude(p => p.SubCategory)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);
        }

        // جلب عنصر العربة بواسطة المنتج والعربة
        public async Task<CartItem?> GetCartItemByProductAsync(int cartId, int productId)
        {
            return await _context.CartItem
                .Include(ci => ci.Product)
                    .ThenInclude(p => p.ProductImage)
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == productId);
        }

        // جلب جميع عناصر العربة لعربة معينة
        public async Task<List<CartItem>> GetCartItemsByCartIdAsync(int cartId)
        {
            return await _context.CartItem

                .Include(ci => ci.Product)
                    .ThenInclude(p => p.ProductImage)
                .Include(ci => ci.Product)
                    .ThenInclude(p => p.SubCategory)
                .Where(ci => ci.CartId == cartId)
                .OrderByDescending(ci => ci.CartItemId)
                .ToListAsync();
        }

        // إضافة عنصر جديد للعربة
        public async Task AddAsync(CartItem item)
        {
            await _context.CartItem.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        // تحديث عنصر في العربة
        public async Task UpdateAsync(CartItem item)
        {
            _context.CartItem.Update(item);
            await _context.SaveChangesAsync();
        }

        // حذف عنصر من العربة
        public async Task<bool> RemoveAsync(int cartItemId)
        {
            var cartItem = await _context.CartItem.FindAsync(cartItemId);
            if (cartItem == null) return false;

            _context.CartItem.Remove(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }

        // حفظ التغييرات
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        // حذف عنصر بواسطة الكائن
        public void Remove(CartItem item)
        {
            _context.CartItem.Remove(item);
        }

        // جلب عدد العناصر في عربة معينة
        public async Task<int> GetCartItemsCountAsync(int cartId)
        {
            return await _context.CartItem
                .Where(ci => ci.CartId == cartId)
                .CountAsync();
        }

        // التحقق من وجود منتج في العربة
        public async Task<bool> ProductExistsInCartAsync(int cartId, int productId)
        {
            return await _context.CartItem
                .AnyAsync(ci => ci.CartId == cartId && ci.ProductId == productId);
        }
        public async Task<CartItem?> GetCartItemAsync(int cartId,
        int productId,int colorId)
        {
            return await _context.CartItem.Include(ci => ci.Product)
                    .ThenInclude(p => p.ProductImage)
                            .FirstOrDefaultAsync(ci =>
                                ci.CartId == cartId &&
                                ci.ProductId == productId &&
                                ci.ColorId == colorId);
        }
    }
}