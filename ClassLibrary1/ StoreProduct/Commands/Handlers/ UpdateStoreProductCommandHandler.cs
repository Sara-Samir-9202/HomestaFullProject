using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace HomeFinish.Application.StoreProduct.Commands.Handlers
{
    public class UpdateStoreProductCommandHandler : IRequestHandler<UpdateStoreProductCommand, StoreProductDto>
    {
        private readonly IStoreProductRepository _repository;
        private readonly IWebHostEnvironment _env;

        public UpdateStoreProductCommandHandler(
            IStoreProductRepository repository,
            IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<StoreProductDto> Handle(UpdateStoreProductCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            // 1. «· Õﬁﬁ „‰ ’Õ… «·»Ì«‰« 
            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative");
            if (dto.Stock < 0)
                throw new ArgumentException("Stock cannot be negative");
            if (dto.DeliveryTime <= 0)
                throw new ArgumentException("Delivery time must be greater than zero");

            // 2. Ã·» «·ﬂÌ«‰
            var storeProduct = await _repository.GetByIdAsync(dto.StoreProductId);
            if (storeProduct == null)
                throw new KeyNotFoundException($"Store product with ID {dto.StoreProductId} not found");

            // 3.  ÕœÌÀ «·»Ì«‰« 
            storeProduct.Price = dto.Price;
            storeProduct.Stock = dto.Stock;
            storeProduct.DeliveryTime = dto.DeliveryTime;

            //  ÕœÌÀ «·ÕﬁÊ· «·ÃœÌœ… (·Ê „ÊÃÊœ…)
            if (!string.IsNullOrWhiteSpace(dto.ProductName))
                storeProduct.ProductName = dto.ProductName;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                storeProduct.Description = dto.Description;

            if (!string.IsNullOrWhiteSpace(dto.Color))
                storeProduct.Color = dto.Color;

            if (dto.Rating.HasValue)
                storeProduct.Rating = dto.Rating;

            if (dto.CategoryId.HasValue)
                storeProduct.CategoryId = dto.CategoryId;

            if (dto.SubCategoryId.HasValue)
                storeProduct.SubCategoryId = dto.SubCategoryId;

            // 4. Õ–› «·’Ê— «·„Õœœ…
            if (dto.ImageIdsToDelete != null && dto.ImageIdsToDelete.Any())
            {
                var imagesToDelete = storeProduct.StoreProductImages
                    ?.Where(img => dto.ImageIdsToDelete.Contains(img.StoreProductImageId))
                    .ToList();

                if (imagesToDelete != null)
                {
                    foreach (var img in imagesToDelete)
                    {
                        // Õ–› «·„·› „‰ «·”Ì—›—
                        var filePath = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                        if (File.Exists(filePath))
                            File.Delete(filePath);

                        _repository.Context.Set<Domain.Entities.StoreProductImage>().Remove(img);
                    }
                }
            }

            // 5. ≈÷«›… ’Ê— ÃœÌœ…
            if (dto.NewImages != null && dto.NewImages.Any())
            {
                foreach (var image in dto.NewImages)
                {
                    var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "storeproducts");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(fileStream, cancellationToken);
                    }

                    await _repository.Context.Set<Domain.Entities.StoreProductImage>().AddAsync(
                        new Domain.Entities.StoreProductImage
                        {
                            StoreProductId = storeProduct.StoreProductId,
                            ImageUrl = $"/images/storeproducts/{fileName}",
                            FileName = fileName
                        }, cancellationToken);
                }
            }

            _repository.Update(storeProduct);
            await _repository.SaveAsync();

            // 6. ≈⁄«œ… Ã·» «·»Ì«‰«  «·„ÕœÀ…
            var updated = await _repository.GetByIdAsync(storeProduct.StoreProductId);
            if (updated == null)
                throw new Exception("Error retrieving updated data.");

            return MapToDto(updated);
        }

        private StoreProductDto MapToDto(Domain.Entities.StoreProduct sp)
        {
            return new StoreProductDto
            {
                StoreProductId = sp.StoreProductId,
                StoreId = sp.StoreId,
                StoreName = sp.Store?.Name ?? "N/A",

                ProductId = sp.ProductId,
                ProductName = sp.ProductName ?? "Unknown",
                Description = sp.Description ?? string.Empty,
                Color = sp.Color,
                Rating = sp.Rating,

                Price = sp.Price,
                Stock = sp.Stock,
                DeliveryTime = sp.DeliveryTime,

                CategoryId = sp.CategoryId ?? 0,
                CategoryName = sp.Category?.Name ?? "N/A",
                SubCategoryId = sp.SubCategoryId ?? 0,
                SubCategoryName = sp.SubCategory?.Name ?? "N/A",

                Images = sp.StoreProductImages?.Select(img => new StoreProductImageDto
                {
                    StoreProductImageId = img.StoreProductImageId,
                    ImageUrl = img.ImageUrl,
                    FileName = img.FileName
                }).ToList() ?? new List<StoreProductImageDto>(),

                OriginalProductPrice = sp.Product?.Price
            };
        }
    }
}