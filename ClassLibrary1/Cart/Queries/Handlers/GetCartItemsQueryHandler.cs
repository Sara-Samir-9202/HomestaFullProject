using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Application.Cart.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class GetCartItemsQueryHandler
        : IRequestHandler<GetCartItemsQuery, List<CartItemDto>>
    {
        private readonly ICartRepository _cartRepository;

        public GetCartItemsQueryHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<List<CartItemDto>> Handle(
            GetCartItemsQuery request,
            CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(request.UserId);

            if (cart == null)
                return new List<CartItemDto>();

            return cart.CartItems.Select(ci => new CartItemDto
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product?.Name ?? "Unknown",
                ProductColors = ci.Product?.Colors?
                    .Select(c => c.Color)
                    .ToList() ?? new List<string>(),
                UnitPrice = ci.UnitPrice,
                Quantity = ci.Quantity,
                CategoryName = ci.Product?.SubCategory?.Name ?? "Uncategorized",
                ProductDiscount = ci.Product?.Discount
            }).ToList();
        }
    }
}
