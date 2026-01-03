using HomeFinish.Application.Cart.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class CheckoutCartCommandHandler : IRequestHandler<CheckoutCartCommand, bool>
    {
        private readonly ICartRepository _cartRepository;

        public CheckoutCartCommandHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> Handle(CheckoutCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var cart = await _cartRepository.GetCartByUserIdAsync(request.UserId);
                if (cart == null || cart.UserId != request.UserId)
                    return false;

                cart.IsCheckedOut = true;
                cart.UpdatedAt = DateTime.UtcNow;
                _cartRepository.Update(cart);
                await _cartRepository.SaveAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
