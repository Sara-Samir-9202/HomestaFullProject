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

        // جلب عربة المستخدم مع العناصر
        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.StoreProduct)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        // التحقق من وجود عربة
        public async Task<bool> CartExistsAsync(string userId)
        {
            return await _context.Carts.AnyAsync(c => c.UserId == userId);
        }

        // إنشاء عربة جديدة
       /* public async Task CreateCartAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }*/

        public async Task CreateCartAsync(string userId)
        {
            var cart = new Cart
            {
                UserId = userId
            };

            await _context.Carts.AddAsync(cart);
        }


        // حذف العربة بالكامل مع العناصر
        public async Task<bool> DeleteCartAsync(int cartId, string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.CartId == cartId && c.UserId == userId);

            if (cart == null) return false;

            _context.CartItem.RemoveRange(cart.CartItems);
            _context.Carts.Remove(cart);
            return true;
        }

        // تنظيف العربة (مسح كل العناصر)
        public async Task ClearCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null && cart.CartItems.Any())
                _context.CartItem.RemoveRange(cart.CartItems);
        }

        // جلب كل العربات
        public async Task<IEnumerable<Cart>> GetAllAsync()
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.StoreProduct)
                .ToListAsync();
        }

        // جلب عربة معينة بالـ ID
        public async Task<Cart?> GetByIdAsync(int id)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.StoreProduct)
                .FirstOrDefaultAsync(c => c.CartId == id);
        }

        // إضافة عربة جديدة (عام)
        public async Task AddAsync(Cart entity)
        {
            await _context.Carts.AddAsync(entity);
        }

        // تحديث العربة
        public void Update(Cart entity)
        {
            _context.Carts.Update(entity);
        }

        // حذف العربة
        public void Delete(Cart entity)
        {
            _context.Carts.Remove(entity);
        }

        // حفظ التغييرات
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        // جلب عربة المستخدم (نفس GetCartByUserIdAsync)
        public async Task<Cart?> GetUserCart(string userId)
        {
            return await GetCartByUserIdAsync(userId);
        }

        // تنظيف العربة (نفس ClearCartAsync)
        public async Task ClearCart(string userId)
        {
            await ClearCartAsync(userId);
        }

        public Task<Cart?> GetCartWithItemsAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task ClearCartAsync(int cartId)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetCartItemsCountAsync(int cartId)
        {
            throw new NotImplementedException();
        }

        Task ICartRepository.GetUserCart(string userId)
        {
            return GetUserCart(userId);
        }

        public Task<Cart?> GetActiveCartByUserIdAsync(string userId)
        {
            throw new NotImplementedException();
        }
    }
}
