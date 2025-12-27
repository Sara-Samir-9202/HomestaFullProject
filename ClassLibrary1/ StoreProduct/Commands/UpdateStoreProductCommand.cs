using HomeFinish.Application.StoreProduct.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Commands
{
    public class UpdateStoreProductCommand : IRequest<StoreProductDto>
    {
        public UpdateStoreProductDto Dto { get; set; } = null!;
    }
}