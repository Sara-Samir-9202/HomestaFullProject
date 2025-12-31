using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class GetCartTotalQueryHandler : IRequestHandler<GetCartTotalQuery, decimal>
    {
        private readonly ICartRepository _cartRepository;

        public GetCartTotalQueryHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<decimal> Handle(GetCartTotalQuery request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(request.UserId);
            if (cart == null) return 0;

            decimal total = 0;

            foreach (var item in cart.CartItems)
            {
                var finalPrice = item.UnitPrice;

                if (item.Product != null && item.Product.Discount > 0)
                {
                    finalPrice -= finalPrice * item.Product.Discount / 100;
                }

                total += finalPrice * item.Quantity;
            }

            return total;
        }

    }
    }
