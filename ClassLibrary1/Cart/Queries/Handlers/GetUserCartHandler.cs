using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Application.Cart.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class GetUserCartHandler : IRequestHandler<GetUserCartQuery, CartDto>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetUserCartHandler(ICartRepository cartRepository, ICurrentUserService currentUserService)
        {
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

        public async Task<CartDto> Handle(GetUserCartQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found for the user.");

            return new CartDto(cart);
        }
    }
}
