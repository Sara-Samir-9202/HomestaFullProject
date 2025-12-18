using HomeFinish.Application.ProductImage.DTOs;
using MediatR;

namespace HomeFinish.Application.ProductImage.Commands
{
    public record DeleteProductImageCommand(int ProductImageId) : IRequest<string>;
}
