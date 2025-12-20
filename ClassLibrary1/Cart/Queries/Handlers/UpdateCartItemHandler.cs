using HomeFinish.Application.Cart.Commands;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class UpdateCartItemHandler : IRequestHandler<UpdateCartItemCommand, bool>
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUserService _currentUserService;

        public UpdateCartItemHandler(
            ICartItemRepository cartItemRepository,
            ICartRepository cartRepository,
            ICurrentUserService currentUserService)
        {
            _cartItemRepository = cartItemRepository;
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

        public async Task<bool> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            // جلب عربة المستخدم
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found for the user.");

            // جلب العنصر المطلوب تحديثه
            var cartItem = await _cartItemRepository.GetCartItemByIdAsync(request.CartItemId);
            if (cartItem == null || cartItem.CartId != cart.CartId)
                throw new Exception("Cart item not found in user's cart.");

            // تحديث الكمية
            cartItem.Quantity = request.Quantity;
            await _cartItemRepository.UpdateAsync(cartItem);

            // حفظ التغييرات
            await _cartRepository.SaveAsync();

            return true;
        }
    }
}
