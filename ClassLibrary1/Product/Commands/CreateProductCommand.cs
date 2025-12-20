using HomeFinish.Application.Product.DTOs;
using MediatR;


namespace HomeFinish.Application.Product.Commands
{
    public record CreateProductCommand(ProductDTO productDTO) : IRequest<string>
    {
        //public ProductDTO productDTO { get; set; }
    }
}
