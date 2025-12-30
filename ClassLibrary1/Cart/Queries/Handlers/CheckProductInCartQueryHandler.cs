using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class CheckProductInCartQueryHandler : IRequestHandler<CheckProductInCartQuery, ProductInCartDto>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;

        public CheckProductInCartQueryHandler(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
        }

        public async Task<ProductInCartDto> Handle(CheckProductInCartQuery request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(request.UserId);

            if (cart == null)
            {
                return new ProductInCartDto
                {
                    IsInCart = false
                };
            }

            var cartItem = await _cartItemRepository.GetCartItemByProductAsync(cart.CartId, request.ProductId);

            if (cartItem == null)
            {
                return new ProductInCartDto
                {
                    IsInCart = false
                };
            }

            return new ProductInCartDto
            {
                IsInCart = true,
                CartItemId = cartItem.CartItemId,
                CurrentQuantity = cartItem.Quantity
            };
        }
    }

}
