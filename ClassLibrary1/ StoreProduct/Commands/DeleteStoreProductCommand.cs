using MediatR;

namespace HomeFinish.Application.StoreProduct.Commands
{
    public class DeleteStoreProductCommand : IRequest<bool>
    {
        public int StoreProductId { get; set; }
    }
}