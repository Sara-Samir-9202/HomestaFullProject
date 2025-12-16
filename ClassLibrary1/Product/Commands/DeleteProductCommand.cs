using MediatR;


namespace HomeFinish.Application.Product.Commands
{
    public class DeleteProductCommand : IRequest<string>
    {
        public int ProductId { get; set; }
        public DeleteProductCommand(int productId)
        {
            ProductId = productId;
        }
    }
}
