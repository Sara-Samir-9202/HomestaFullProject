using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace HomeFinish.Application.ProductImage.Commands.Handlers
{
    public class UpdateProductImageCommandHandler : IRequestHandler<UpdateProductImageCommand, CreatedProductImageDto>
    {
        private readonly IProductImageRepository _productImageRepository;

        public UpdateProductImageCommandHandler(IProductImageRepository productImageRepository)
        {
            _productImageRepository = productImageRepository;
        }

        public async Task<CreatedProductImageDto> Handle(UpdateProductImageCommand request, CancellationToken cancellationToken)
        {
            // جلب الصورة الحالية
            var productImage = await _productImageRepository.GetByIdAsync(request.ProductImageId);
            if (productImage == null)
                throw new KeyNotFoundException("Product image not found");

            // Upload new file
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "product-images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.Image.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.Image.CopyToAsync(stream, cancellationToken);
            }

            var imageUrl = $"/product-images/{fileName}";

            // Optional: delete old file
            var oldFilePath = Path.Combine(uploadsFolder, productImage.FileName);
            if (File.Exists(oldFilePath))
            {
                File.Delete(oldFilePath);
            }

            // Update entity
            productImage.ImageUrl = imageUrl;
            productImage.FileName = fileName;

            _productImageRepository.Update(productImage);
            await _productImageRepository.SaveAsync();

            return new CreatedProductImageDto
            {
                ProductImageId = productImage.ProductImageId,
                ImageUrl = productImage.ImageUrl
            };
        }
    }
}
