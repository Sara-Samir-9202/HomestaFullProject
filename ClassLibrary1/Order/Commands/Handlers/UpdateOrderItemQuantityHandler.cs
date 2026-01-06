using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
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
            var order = await _orderRepo.GetOrderByOrderItemId(request.OrderItemId);
            if (order == null)
                throw new BusinessException("Order not found");
            if (order.Status == OrderStatus.Processing)
                throw new BusinessException("Can't update order item after Placing");
            var item = await _orderItemRepo.GetByIdAsync(request.OrderItemId);
            if (item == null) return false;

            item.Quantity = request.Quantity;

             
            order.TotalPrice = order.OrderItems.Sum(i => i.UnitPrice * i.Quantity);

             _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
            return true;
        }
    }

}
