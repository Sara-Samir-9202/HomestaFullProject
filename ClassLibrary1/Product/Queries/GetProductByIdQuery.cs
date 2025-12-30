using HomeFinish.Application.Product.DTOs;
using MediatR;

namespace HomeFinish.Application.Product.Queries
{
    public record GetProductByIdQuery(int Id) : IRequest<ProductDTO>
    {
        //public int Id { get; set; }

    }
}
