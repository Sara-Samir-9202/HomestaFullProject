using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class GetCartItemsCountQueryHandler : IRequestHandler<GetCartItemsCountQuery, CartCountDto>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;

        public GetCartItemsCountQueryHandler(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
        }

        public async Task<CartCountDto> Handle(GetCartItemsCountQuery request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(request.UserId);
            if (cart == null)
            {
                return new CartCountDto { Count = 0 };
            }

            var items = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.CartId);
            var count = items.Sum(ci => ci.Quantity);

            return new CartCountDto { Count = count };
        }
    }
}
