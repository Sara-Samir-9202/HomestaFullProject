using HomeFinish.Application.StoreProduct.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Commands
{
    public class CreateStoreProductCommand : IRequest<StoreProductDto>
    {
        public CreateStoreProductDto Dto { get; set; } = null!;
    }
}