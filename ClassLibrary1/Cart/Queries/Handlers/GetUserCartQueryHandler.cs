using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Application.User.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class GetUserCartQueryHandler : IRequestHandler<GetUserCartQuery, CartDto?>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IMediator _mediator;

        public GetUserCartQueryHandler(ICartRepository cartRepository, IMediator mediator)
        {
            _cartRepository = cartRepository;
            _mediator = mediator;
        }

        public async Task<CartDto?> Handle(GetUserCartQuery request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(request.UserId);

            // إنشاء عربة جديدة إذا لم تكن موجودة
            if (cart == null)
            {
                var createCommand = new Commands.CreateCartCommand { UserId = request.UserId };
                return await _mediator.Send(createCommand, cancellationToken);
            }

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
                    // ProductColor = ci.Product?.Colors ?? "N/A",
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