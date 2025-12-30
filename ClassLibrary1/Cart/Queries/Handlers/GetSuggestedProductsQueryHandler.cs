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
    public class GetSuggestedProductsQueryHandler : IRequestHandler<GetSuggestedProductsQuery, List<SuggestedProductDto>>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public GetSuggestedProductsQueryHandler(
            ICartRepository cartRepository,
            IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async Task<List<SuggestedProductDto>> Handle(GetSuggestedProductsQuery request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(request.UserId);
            var cartProductIds = cart?.CartItems.Select(ci => ci.ProductId).ToList() ?? new List<int>();

            var products = await _productRepository.GetAllAsync();

            var suggested = products
                .Where(p => !cartProductIds.Contains(p.ProductId) && p.Quantity > 0)
                .OrderByDescending(p => p.Rating)
                .ThenByDescending(p => p.Discount)
                .Take(request.Count)
                .Select(p => new SuggestedProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    ImageUrl = p.ProductImage.FirstOrDefault()?.ImageUrl,
                    Price = p.Price,

                    // ✅ Discount = int
                    DiscountPrice = p.Discount > 0
                        ? p.Price - (p.Price * p.Discount / 100)
                        : (decimal?)null,

                    Rating = p.Rating, // ✅ int
                    CategoryName = p.SubCategory?.Name ?? "Uncategorized",
                    IsOnSale = p.Discount > 0
                })
                .ToList();

            return suggested;
        }


    }
}