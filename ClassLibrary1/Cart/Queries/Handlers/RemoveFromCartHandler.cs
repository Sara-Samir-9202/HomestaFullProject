using HomeFinish.Application.Cart.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class RemoveFromCartHandler : IRequestHandler<RemoveFromCartCommand, bool>
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUserService _currentUserService;

        public RemoveFromCartHandler(
            ICartItemRepository cartItemRepository,
            ICartRepository cartRepository,
            ICurrentUserService currentUserService)
        {
            _cartItemRepository = cartItemRepository;
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

        public async Task<bool> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            // التأكد أن العنصر موجود ضمن عربة المستخدم
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found for the user.");

            var item = await _cartItemRepository.GetCartItemByIdAsync(request.CartItemId);
            if (item == null || item.CartId != cart.CartId)
                throw new Exception("Cart item not found in user's cart.");

            // إزالة العنصر
            var result = await _cartItemRepository.RemoveAsync(request.CartItemId);

            // حفظ التغييرات
            await _cartRepository.SaveAsync();

            return result;
        }
    }
}
