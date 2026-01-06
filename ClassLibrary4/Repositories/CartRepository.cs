using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly HomeFinishDbContext _context;

        public CartRepository(HomeFinishDbContext context)
        {
            _context = context;
        }

        // جلب عربة المستخدم مع العناصر والصور
        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Color)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImage)
                .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsCheckedOut);
        }

        // جلب عربة المستخدم مع كل التفاصيل
        public async Task<Cart?> GetCartWithItemsAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                 .ThenInclude(ci => ci.Color)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImage)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.SubCategory)
                .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsCheckedOut);
        }

        // التحقق من وجود عربة نشطة
        public async Task<bool> CartExistsAsync(string userId)
        {
            return await _context.Carts
                .AnyAsync(c => c.UserId == userId && !c.IsCheckedOut);
        }

        // إنشاء عربة جديدة للمستخدم
        public async Task CreateCartAsync(string userId)
        {
            var cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                IsCheckedOut = false
            };

            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        // تنظيف العربة (حذف جميع العناصر)
        public async Task ClearCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsCheckedOut);

            if (cart != null && cart.CartItems.Any())
            {
                _context.CartItem.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }
        }

        // حذف العربة بالكامل
        public async Task<bool> DeleteCartAsync(int cartId, string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.CartId == cartId && c.UserId == userId);

            if (cart == null) return false;

            _context.CartItem.RemoveRange(cart.CartItems);
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return true;
        }

        // جلب عدد العناصر في العربة
        public async Task<int> GetCartItemsCountAsync(int cartId)
        {
            return await _context.CartItem
                .Where(ci => ci.CartId == cartId)
                .SumAsync(ci => ci.Quantity);
        }

        // جلب العربة النشطة للمستخدم
        public async Task<Cart?> GetActiveCartByUserIdAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImage)
                .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsCheckedOut);
        }

        // إضافة عربة جديدة
        public async Task AddAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }

        // تحديث العربة
        public void Update(Cart cart)
        {
            _context.Carts.Update(cart);
        }

        // حذف العربة
        public void Delete(Cart cart)
        {
            _context.Carts.Remove(cart);
        }

        // حفظ التغييرات
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        // جلب عربة المستخدم (wrapper method)
        public async Task GetUserCart(string userId)
        {
            await GetCartByUserIdAsync(userId);
        }

        // جلب جميع العربات (للـ Admin)
        public async Task<IEnumerable<Cart>> GetAllAsync()
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .Include(c => c.User)
                .ToListAsync();
        }

        // جلب عربة بالـ ID
        public async Task<Cart?> GetByIdAsync(int id)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Color)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImage)
                .FirstOrDefaultAsync(c => c.CartId == id);
        }
    }
}