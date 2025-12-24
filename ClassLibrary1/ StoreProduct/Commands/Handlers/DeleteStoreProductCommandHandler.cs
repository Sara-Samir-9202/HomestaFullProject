using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace HomeFinish.Application.StoreProduct.Commands.Handlers
{
    public class DeleteStoreProductCommandHandler : IRequestHandler<DeleteStoreProductCommand, bool>
    {
        private readonly IStoreProductRepository _repository;
        private readonly IWebHostEnvironment _env;

        public DeleteStoreProductCommandHandler(
            IStoreProductRepository repository,
            IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<bool> Handle(DeleteStoreProductCommand request, CancellationToken cancellationToken)
        {
            
            var storeProduct = await _repository.GetByIdAsync(request.StoreProductId);

            if (storeProduct == null)
                return false;

          
            if (storeProduct.StoreProductImages != null && storeProduct.StoreProductImages.Any())
            {
                foreach (var image in storeProduct.StoreProductImages)
                {
                    try
                    {
                        var filePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));

                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        
                        Console.WriteLine($"Failed to delete image file: {ex.Message}");
                    }
                }
            }

             
            _repository.Delete(storeProduct);
            await _repository.SaveAsync();

            return true;
        }
    }
}