using HomeFinish.Application.Cart.DTOs;
using MediatR;
namespace HomeFinish.Application.Cart.Commands
{
    public class AddToCartCommand : IRequest<AddToCartResponseDto>
    {
        public string UserId { get; set; } = null!;
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
        public string ColorName { get; set; }
    }
}