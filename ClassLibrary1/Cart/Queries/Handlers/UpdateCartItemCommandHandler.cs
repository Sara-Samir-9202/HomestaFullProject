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
                if (cartItem == null)
                    throw new Exception("Cart item not found");

                if (cartItem.Cart?.UserId != request.UserId)
                    throw new Exception("Unauthorized: You cannot modify this cart item");

                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null)
                    throw new Exception("Product not found");

                if (product.Quantity < request.Quantity)
                    throw new Exception($"Insufficient stock. Only {product.Quantity} items available");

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
