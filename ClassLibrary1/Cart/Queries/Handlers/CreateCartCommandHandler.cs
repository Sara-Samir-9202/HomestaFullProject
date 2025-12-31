using HomeFinish.Application.Cart.Commands;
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
    public class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, CartDto>
    {
        private readonly ICartRepository _cartRepository;

        public CreateCartCommandHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<CartDto> Handle(CreateCartCommand request, CancellationToken cancellationToken)
        {
            // التحقق من عدم وجود عربة نشطة
            var existingCart = await _cartRepository.GetCartByUserIdAsync(request.UserId);
            if (existingCart != null)
            {
                return MapToDto(existingCart);
            }

            // إنشاء عربة جديدة
            await _cartRepository.CreateCartAsync(request.UserId);

            var newCart = await _cartRepository.GetCartByUserIdAsync(request.UserId);
            return MapToDto(newCart!);
        }

        private CartDto MapToDto(Domain.Entities.Cart cart)
        {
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
                    //ProductColor = ci.Product?.Colors ?? "N/A",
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