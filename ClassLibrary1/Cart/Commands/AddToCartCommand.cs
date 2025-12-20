using MediatR;
namespace HomeFinish.Application.Cart.Commands
{
    public class AddToCartCommand : IRequest<bool>
    {
        public int StoreProductId { get; }
        public int Quantity { get; }

        public AddToCartCommand(int storeProductId, int quantity)
        {
            StoreProductId = storeProductId;
            Quantity = quantity;
        }
    }
}
