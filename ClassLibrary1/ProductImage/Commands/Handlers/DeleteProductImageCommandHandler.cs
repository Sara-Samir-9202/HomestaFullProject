using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.ProductImage.Commands.Handlers
{
    public class DeleteProductImageCommandHandler : IRequestHandler<DeleteProductImageCommand, string>
    {
        private readonly IProductImageRepository _repo;

        public DeleteProductImageCommandHandler(IProductImageRepository repo)
        {
            _repo = repo;
        }

        public async Task<string> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var image = await _repo.GetByIdAsync(request.ProductImageId);

                if (image == null)
                    return "Image not found";
                if (!string.IsNullOrEmpty(image.FileName))
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "product-images", image.FileName);
                    if (File.Exists(filePath))
                        File.Delete(filePath);
                }
                _repo.Delete(image);
                await _repo.SaveAsync();
                return "Deleted successfully";
            }
            catch (Exception ex)
            {
                return $"Failed: {ex.Message}";
            }
        }
    }
}
