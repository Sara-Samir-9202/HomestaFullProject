using HomeFinish.Application.Cart.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Handlers
{
    public class ClearCartHandler : IRequestHandler<ClearCartCommand, bool>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUserService _currentUserService;

        public ClearCartHandler(ICartRepository cartRepository, ICurrentUserService currentUserService)
        {
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

        public async Task<bool> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found. It should be created at login.");

            // استخدمي cart.CartId لأنه int
            await _cartRepository.ClearCartAsync(cart.CartId);
            await _cartRepository.SaveAsync();


            return true;
        }
    }
}
