using HomeFinish.Application.Cart.Commands;
using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, AddToCartResponseDto>
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductRepository _productRepository;

        public AddToCartCommandHandler(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
        }
        public async Task<AddToCartResponseDto> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // 1️⃣ Validate input
                if (request.Quantity <= 0)
                {
                    return new AddToCartResponseDto
                    {
                        Success = false,
                        Message = "Quantity must be greater than zero"
                    };
                }

                if (String.IsNullOrWhiteSpace(request.ColorName))
                {
                    return new AddToCartResponseDto
                    {
                        Success = false,
                        Message = "Color name is required"
                    };
                }

                // 2️⃣ Get product
                var product = await _productRepository.GetProductByIdAsync(request.ProductId);
                if (product == null)
                {
                    return new AddToCartResponseDto
                    {
                        Success = false,
                        Message = "Product not found"
                    };
                }
                var selectedColor = product.Colors
                    .FirstOrDefault(c => c.Color.ToLower() == request.ColorName.ToLower());
                // 3️⃣ Validate color
                if (selectedColor == null)
                {
                    return new AddToCartResponseDto
                    {
                        Success = false,
                        Message = "Invalid color selected"
                    };
                }
                var colorId = selectedColor.Id;
                // 4️⃣ Validate stock
                if (product.Quantity < request.Quantity)
                {
                    return new AddToCartResponseDto
                    {
                        Success = false,
                        Message = $"Only {product.Quantity} items available in stock"
                    };
                }

                // 5️⃣ Get or create cart
                var cart = await _cartRepository.GetCartByUserIdAsync(request.UserId);

                if (cart == null)
                {
                    await _cartRepository.CreateCartAsync(request.UserId);
                    cart = await _cartRepository.GetCartByUserIdAsync(request.UserId);
                }

                if (cart == null)
                {
                    return new AddToCartResponseDto
                    {
                        Success = false,
                        Message = "Failed to create cart"
                    };
                }


                // 6️⃣ Check existing cart item (same product + same color)
                var existingCartItem = await _cartItemRepository
                    .GetCartItemAsync(cart.CartId, request.ProductId, colorId);

                if (existingCartItem != null)
                {
                    var newQuantity = existingCartItem.Quantity + request.Quantity;

                    if (newQuantity > product.Quantity)
                    {
                        return new AddToCartResponseDto
                        {
                            Success = false,
                            Message = $"Cannot add more. Only {product.Quantity} items available"
                        };
                    }

                    existingCartItem.Quantity = newQuantity;
                    await _cartItemRepository.UpdateAsync(existingCartItem);

                    var totalItems = await GetTotalItemsInCart(cart.CartId);

                    return new AddToCartResponseDto
                    {
                        Success = true,
                        Message = "Product quantity updated in cart",
                        CartItemId = existingCartItem.CartItemId,
                        TotalItems = totalItems
                    };
                }

                // 7️⃣ Add new cart item
                var cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = request.ProductId,
                    ColorId = colorId,
                    Quantity = request.Quantity,
                    UnitPrice = product.Price
                };

                await _cartItemRepository.AddAsync(cartItem);

                var totalItemsCount = await GetTotalItemsInCart(cart.CartId);

                return new AddToCartResponseDto
                {
                    Success = true,
                    Message = "Product added to cart successfully",
                    CartItemId = cartItem.CartItemId,
                    TotalItems = totalItemsCount
                };
            }
            catch (Exception ex)
            {
                return new AddToCartResponseDto
                {
                    Success = false,
                    Message = $"Error adding to cart: {ex.Message}"
                };
            }
        }


        private async Task<int> GetTotalItemsInCart(int cartId)
        {
            var items = await _cartItemRepository.GetCartItemsByCartIdAsync(cartId);
            return items.Sum(ci => ci.Quantity);
        }
    }
}
