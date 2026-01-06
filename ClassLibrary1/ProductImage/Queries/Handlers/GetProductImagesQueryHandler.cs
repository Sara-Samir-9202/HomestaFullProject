using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.ProductImage.Queries.Handlers
{
    public class GetProductImagesQueryHandler : IRequestHandler<GetProductImagesQuery, ProductImageDto>
    {
        private readonly IProductImageRepository _repo;

        public GetProductImagesQueryHandler(IProductImageRepository repo)
        {
            _repo = repo;
        }

        public async Task<ProductImageDto> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
        {
            var images = await _repo.GetAllImageAsync(i => i.ProductId == request.ProductId);

            var result = new ProductImageDto
            {
                ProductId = request.ProductId,
                Images = images.Select(img => new ProductImageItemDto
                {
                    ProductImageId = img.ProductImageId,
                    ImageUrl = img.ImageUrl
                }).ToList()
            };

            return result;
        }
    }
}
