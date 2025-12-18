using HomeFinish.Application.ProductImage.DTOs;
using MediatR;
using System.Collections.Generic;

namespace HomeFinish.Application.ProductImage.Queries
{
    public record GetProductImagesQuery(int ProductId) : IRequest<List<ProductImageDto>>;
}
