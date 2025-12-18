using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.ProductImage.Commands.Handlers
{
    public class ProductImageCommandHandler : IRequestHandler<ProductImageCommand, string>
    {
 
        private readonly IProductImageRepository _productImageRepository;

        public ProductImageCommandHandler(IProductImageRepository productImageRepository)
        {
            _productImageRepository = productImageRepository;
        }

        public async Task<string> Handle(ProductImageCommand request, CancellationToken cancellationToken)
        {
            if (request.Image == null || request.Image.Length == 0)
                throw new Exception("Image is required");


            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "product-images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{Path.GetExtension(request.Image.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.Image.CopyToAsync(stream, cancellationToken);
            }

            var imageUrl = $"/product-images/{fileName}";

            var productImage = new Domain.Entities.ProductImage
            {
                ProductId = request.ProductId,
                FileName = fileName,
                ImageUrl = imageUrl
            };

            await _productImageRepository.AddAsync(productImage);
            await _productImageRepository.SaveAsync();

            return imageUrl;
        }
    }
}
