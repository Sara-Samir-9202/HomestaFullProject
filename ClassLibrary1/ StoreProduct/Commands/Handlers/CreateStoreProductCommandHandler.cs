using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace HomeFinish.Application.StoreProduct.Commands.Handlers
{
    public class CreateStoreProductCommandHandler : IRequestHandler<CreateStoreProductCommand, StoreProductDto>
    {
        private readonly IStoreProductRepository _repository;
        private readonly IWebHostEnvironment _env;  

        public CreateStoreProductCommandHandler(
            IStoreProductRepository repository,
            IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<StoreProductDto> Handle(CreateStoreProductCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

             
            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative");
            if (dto.Stock < 0)
                throw new ArgumentException("Stock cannot be negative");
            if (dto.DeliveryTime <= 0)
                throw new ArgumentException("Delivery time must be greater than zero");

             
            var existing = await _repository.GetStoreProductAsync(dto.StoreId, dto.ProductId);
            if (existing != null)
                throw new InvalidOperationException(
                    $"Product already exists in this store (StoreId: {dto.StoreId}, ProductId: {dto.ProductId})");

            
            var storeProduct = new Domain.Entities.StoreProduct
            {
                StoreId = dto.StoreId,
                ProductId = dto.ProductId,

                 
                ProductName = dto.ProductName,
                Description = dto.Description,
                Color = dto.Color,
                Rating = dto.Rating,
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId,

                // Store-specific info
                Price = dto.Price,
                Stock = dto.Stock,
                DeliveryTime = dto.DeliveryTime
            };

            await _repository.AddAsync(storeProduct);
            await _repository.SaveAsync();

           
            if (dto.Images != null && dto.Images.Any())
            {
                var imagesList = new List<Domain.Entities.StoreProductImage>();

                foreach (var image in dto.Images)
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

                    imagesList.Add(new Domain.Entities.StoreProductImage
                    {
                        StoreProductId = storeProduct.StoreProductId,
                        ImageUrl = $"/images/storeproducts/{fileName}",
                        FileName = fileName
                    });
                }

                // ≈÷«›… «·’Ê— ··‹ context
                foreach (var img in imagesList)
                {
                    await _repository.Context.Set<Domain.Entities.StoreProductImage>().AddAsync(img, cancellationToken);
                }

                await _repository.SaveAsync();
            }

             
            var created = await _repository.GetByIdAsync(storeProduct.StoreProductId);

            if (created == null)
                throw new Exception("Error retrieving the created store product.");
 
            return MapToDto(created);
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