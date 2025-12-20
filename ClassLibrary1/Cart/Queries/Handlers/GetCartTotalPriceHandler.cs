using HomeFinish.Application.Cart.Queries;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class GetCartTotalPriceHandler : IRequestHandler<GetCartTotalPriceQuery, decimal>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetCartTotalPriceHandler(ICartRepository cartRepository, ICurrentUserService currentUserService)
        {
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

        public async Task<decimal> Handle(GetCartTotalPriceQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) return 0m;

            return cart.CartItems?.Sum(CartItem => CartItem.Quantity * CartItem.StoreProduct.Price) ?? 0m;
        }
    }
}

