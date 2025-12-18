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

            if (images == null || !images.Any())
                return new List<ProductImageDto>();

            return images.Select(i => new ProductImageDto
            {
                ProductImageId = i.ProductImageId,
                ProductId = i.ProductId,
                FileName = i.FileName,
                ImageUrl = i.ImageUrl,
                Image = null
            }).ToList();
        }
    }
}
