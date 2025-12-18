using MediatR;
using Microsoft.AspNetCore.Http;

namespace HomeFinish.Application.ProductImage.Commands
{
    public record ProductImageCommand(
        int ProductId,
        IFormFile Image
    ) : IRequest<string>;
}