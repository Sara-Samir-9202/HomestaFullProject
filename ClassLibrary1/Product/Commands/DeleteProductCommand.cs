using MediatR;


namespace HomeFinish.Application.Product.Commands
{
    public record DeleteProductCommand(int productId) : IRequest<bool>
    {
        //public int ProductId { get; set; }
    }
}
