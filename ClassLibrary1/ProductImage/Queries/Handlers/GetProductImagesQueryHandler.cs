using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.ProductImage.Queries.Handlers
{
    public class GetProductImagesQueryHandler : IRequestHandler<GetProductImagesQuery, List<ProductImageDto>>
    {
        private readonly IProductImageRepository _repo;

        public GetProductImagesQueryHandler(IProductImageRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ProductImageDto>> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
        {
            var images = await _repo.GetAllImageAsync(i => i.ProductId == request.ProductId);

            return images
                .GroupBy(i => i.ProductId)
                .Select(g => new ProductImageDto
                {
                    ProductId = g.Key,
                    ImageUrls = g.Select(img => img.ImageUrl).ToList() // URLs only
                })
                .ToList();
        }


    }
}
