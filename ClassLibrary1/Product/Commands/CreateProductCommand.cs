using HomeFinish.Application.Product.DTOs;
using MediatR;


namespace HomeFinish.Application.Product.Commands
{
    public class CreateProductCommand : IRequest<string>
    {
        public ProductDTO productDTO { get; set; }
    }
}
