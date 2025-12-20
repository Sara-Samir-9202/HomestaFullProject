using HomeFinish.Application.Cart.Commands;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class AddToCartHandler : IRequestHandler<AddToCartCommand, bool>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICurrentUserService _currentUserService;

        public AddToCartHandler(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            ICurrentUserService currentUserService)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _currentUserService = currentUserService;
        }

        public async Task<bool> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            // جلب عربة المستخدم (يجب أن تكون موجودة)
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found for user. It should be created at login.");

            // التحقق إذا المنتج موجود بالفعل في العربة
            var existingItem = await _cartItemRepository.GetCartItemByProductAsync(cart.CartId, request.StoreProductId);
            if (existingItem != null)
            {
                // تحديث الكمية لو العنصر موجود
                existingItem.Quantity += request.Quantity;
                await _cartItemRepository.UpdateAsync(existingItem);
            }
            else
            {
                // إضافة عنصر جديد
                var newItem = new CartItem
                {
                    CartId = cart.CartId,
                    StoreProductId = request.StoreProductId,
                    Quantity = request.Quantity
                };
                await _cartItemRepository.AddAsync(newItem);
            }

            // حفظ التغييرات
            await _cartRepository.SaveAsync();

            return true;
        }
    }
}
