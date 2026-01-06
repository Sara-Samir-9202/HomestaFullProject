using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace HomeFinish.Application.ProductImage.Commands.Handlers
{
    public class ProductImagesCommandHandler : IRequestHandler<ProductImageCommand, List<CreatedProductImageDto>>
    {
        private readonly IProductImageRepository _productImageRepository;

        public ProductImagesCommandHandler(IProductImageRepository productImageRepository)
        {
            _productImageRepository = productImageRepository;
        }

        public async Task<List<CreatedProductImageDto>> Handle(ProductImageCommand request, CancellationToken cancellationToken)
        {
            if (request.Images == null || request.Images.Count == 0)
                throw new Exception("At least one image is required.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "product-images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var createdImages = new List<CreatedProductImageDto>();

            foreach (var image in request.Images)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream, cancellationToken);
                }

                var imageUrl = $"/product-images/{fileName}";

                var productImage = new HomeFinish.Domain.Entities.ProductImage
                {
                    ProductId = request.ProductId,
                    FileName = fileName,
                    ImageUrl = imageUrl
                };

                await _productImageRepository.AddAsync(productImage);
                await _productImageRepository.SaveAsync(); // Save to generate ID

                createdImages.Add(new CreatedProductImageDto
                {
                    ProductImageId = productImage.ProductImageId,
                    ImageUrl = imageUrl
                });
            }

            return createdImages;
        }
    }
}
