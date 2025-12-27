using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class UpdateOrderItemQuantityHandler : IRequestHandler<UpdateOrderItemQuantityCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IOrderItemRepo _orderItemRepo;

        public UpdateOrderItemQuantityHandler(IOrderRepo orderRepo, IOrderItemRepo orderItemRepo)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
        }

        public async Task<bool> Handle(UpdateOrderItemQuantityCommand request, CancellationToken cancellationToken)
        {
            var item = await _orderItemRepo.GetByIdAsync(request.OrderItemId);
            if (item == null) return false;

            item.Quantity = request.Quantity;

            var order = await _orderRepo.GetOrderByIdAsync(item.OrderId);
            order.TotalPrice = order.OrderItems.Sum(i => i.UnitPrice * i.Quantity);

             _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
            return true;
        }
    }

}
