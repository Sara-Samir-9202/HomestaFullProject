using HomeFinish.Application.Product.DTOs;
using MediatR;

namespace HomeFinish.Application.Product.Queries
{
    public class GetAllProductQuery : IRequest<List<ProductDTO>>
    {

    }
}
