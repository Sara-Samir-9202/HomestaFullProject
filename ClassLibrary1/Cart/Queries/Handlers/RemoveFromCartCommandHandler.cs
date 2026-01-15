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
    public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand, bool>
    {
        private readonly ICartItemRepository _cartItemRepository;

        public RemoveFromCartCommandHandler(ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }

        public async Task<bool> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var cartItem = await _cartItemRepository.GetCartItemByIdAsync(request.CartItemId);
                if (cartItem == null || cartItem.Cart?.UserId != request.UserId)
                    return false;

                return await _cartItemRepository.RemoveAsync(request.CartItemId);
            }
            catch
            {
                return false;
            }
        }
    }
}

