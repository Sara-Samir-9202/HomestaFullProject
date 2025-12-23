using MediatR;
namespace HomeFinish.Application.Cart.Commands
{
    public class AddToCartCommand : IRequest<bool>
    {
        public int ProductId { get; }
        public int Quantity { get; }

        public AddToCartCommand(int productId, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }
}
