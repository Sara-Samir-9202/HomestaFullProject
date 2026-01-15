using HomeFinish.Application.ProductImage.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace HomeFinish.Application.ProductImage.Commands
{
    public class UpdateProductImageCommand : IRequest<CreatedProductImageDto>
    {
        public int ProductImageId { get; set; }
        public IFormFile Image { get; set; } = default!;
    }
}
