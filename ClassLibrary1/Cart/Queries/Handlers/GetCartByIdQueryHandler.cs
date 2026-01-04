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
    public class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, CartDto?>
    {
        private readonly ICartRepository _cartRepository;

        public GetCartByIdQueryHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<CartDto?> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(request.UserId);

            if (cart == null || cart.UserId != request.UserId)
                return null;

            return new CartDto
            {
                CartId = cart.CartId,
                UserId = cart.UserId,
                CreatedAt = cart.CreatedAt,
                CartItems = cart.CartItems.Select(ci => new CartItemDto
                {
                    CartItemId = ci.CartItemId,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product?.Name ?? "Unknown",
                    // ProductColors = ci.Product?.Colors ?? "N/A",
                    ProductColors = ci.Product?.Colors
                   .Select(c => c.Color)
                   .ToList() ?? new List<string>(),

                    // ProductImageUrl = ci.Product?.ProductImage?.FirstOrDefault()?.ImageUrl,
                    UnitPrice = ci.UnitPrice,
                    Quantity = ci.Quantity,
                    CategoryName = ci.Product?.SubCategory?.Name ?? "Uncategorized",
                    ProductDiscount = ci.Product?.Discount
                }).ToList()
            };
        }
    }
}
