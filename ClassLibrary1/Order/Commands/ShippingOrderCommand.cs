using HomeFinish.Application.Order.DTOs;
using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class ShippingOrderCommand : IRequest<int>
    {
        public string UserId { get; set; }
        public CompleteOrderInfoDto Info { get; set; }
    }
}
