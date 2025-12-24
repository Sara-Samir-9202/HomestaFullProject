using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Application.StoreProduct.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries.Handlers
{
    public class GetStoreProductsByStoreIdQueryHandler
        : IRequestHandler<GetStoreProductsByStoreIdQuery, IEnumerable<StoreProductDto>>
    {
        private readonly IStoreProductRepository _repository;

        public GetStoreProductsByStoreIdQueryHandler(IStoreProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<StoreProductDto>> Handle(
            GetStoreProductsByStoreIdQuery request,
            CancellationToken cancellationToken)
        {
            var storeProducts = await _repository.GetProductsByStoreIdAsync(request.StoreId);

            return storeProducts.Select(sp => new StoreProductDto
            {
                StoreProductId = sp.StoreProductId,
                StoreId = sp.StoreId,
                StoreName = sp.Store?.Name ?? string.Empty,

                ProductId = sp.ProductId,
                ProductName = sp.ProductName ?? sp.Product?.Name ?? "Unknown",
                Description = sp.Description ?? sp.Product?.Description ?? string.Empty,
                Color = sp.Color ?? sp.Product?.Color,
                Rating = sp.Rating ?? sp.Product?.Rating,

                Price = sp.Price,
                Stock = sp.Stock,
                DeliveryTime = sp.DeliveryTime,

                CategoryId = sp.CategoryId ?? sp.Product?.SubCategory?.CategoryId ?? 0,
                CategoryName = sp.Category?.Name ?? sp.Product?.SubCategory?.Category?.Name ?? string.Empty,
                SubCategoryId = sp.SubCategoryId ?? sp.Product?.SubCategoryId ?? 0,
                SubCategoryName = sp.SubCategory?.Name ?? sp.Product?.SubCategory?.Name ?? string.Empty,

                 
                Images = sp.StoreProductImages?.Select(img => new StoreProductImageDto
                {
                    StoreProductImageId = img.StoreProductImageId,
                    ImageUrl = img.ImageUrl,
                    FileName = img.FileName
                }).ToList() ?? new List<StoreProductImageDto>(),

                 
                OriginalProductPrice = sp.Product?.Price
            });  
        }
    }
}