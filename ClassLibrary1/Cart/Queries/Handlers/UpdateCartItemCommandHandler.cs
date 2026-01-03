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
    public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, bool>
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductRepository _productRepository;

        public UpdateCartItemCommandHandler(
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository)
        {
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var cartItem = await _cartItemRepository.GetCartItemByIdAsync(request.CartItemId);
                if (cartItem == null || cartItem.Cart?.UserId != request.UserId)
                    return false;

                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null || product.Quantity < request.Quantity)
                    return false;

                cartItem.Quantity = request.Quantity;
                await _cartItemRepository.UpdateAsync(cartItem);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
