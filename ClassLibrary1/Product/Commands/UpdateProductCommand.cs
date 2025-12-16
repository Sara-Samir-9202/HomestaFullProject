

using HomeFinish.Application.Product.DTOs;
using MediatR;

namespace HomeFinish.Application.Product.Commands
{
    public class UpdateProductCommand : IRequest<string>
    {
        public int productId { get; set; }
        public ProductDTO productDTO { get; set; }

    }
}
