using HomeFinish.Application.Cart.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class GetCartItemsCountHandler : IRequestHandler<GetCartItemsCountQuery, int>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetCartItemsCountHandler(ICartRepository cartRepository, ICurrentUserService currentUserService)
        {
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

        public async Task<int> Handle(GetCartItemsCountQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) return 0;

            return cart.CartItems?.Sum(ci => ci.Quantity) ?? 0;
        }
    }
}
