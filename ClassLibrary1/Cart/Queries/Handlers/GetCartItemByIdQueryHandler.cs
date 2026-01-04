using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class GetCartItemByIdQueryHandler : IRequestHandler<GetCartItemByIdQuery, CartItemDto?>
    {
        private readonly ICartItemRepository _cartItemRepository;

        public GetCartItemByIdQueryHandler(ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }

        public async Task<CartItemDto?> Handle(GetCartItemByIdQuery request, CancellationToken cancellationToken)
        {
           
            var cartItem = await _cartItemRepository.GetCartItemByIdAsync(request.CartItemId);

            if (cartItem == null)
                return null;

            if (cartItem.Cart?.UserId != request.UserId)
                return null; 

            
            var dto = new CartItemDto
            {
                CartItemId = cartItem.CartItemId,
                ProductId = cartItem.ProductId,
                ProductName = cartItem.Product?.Name,
                ProductColors = cartItem.Product?.Colors
                   .Select(c => c.Color)
                   .ToList() ?? new List<string>(),
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.UnitPrice,
                CategoryName = cartItem.Product?.SubCategory?.Name ?? "Uncategorized",
                ProductDiscount = cartItem.Product?.Discount
            };

            return dto;
        }
    }

}
