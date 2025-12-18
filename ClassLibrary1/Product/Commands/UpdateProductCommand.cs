

using HomeFinish.Application.Product.DTOs;
using MediatR;

namespace HomeFinish.Application.Product.Commands
{
    public record UpdateProductCommand(int productId,ProductDTO ProductDTO) : IRequest<string>
    {
        //public int productId { get; set; }
        //public ProductDTO productDTO { get; set; }

    }
}
