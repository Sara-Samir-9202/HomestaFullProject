using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class DeleteOrderItemHandler : IRequestHandler<DeleteOrderItemCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IOrderItemRepo _orderItemRepo;

        public DeleteOrderItemHandler(IOrderRepo orderRepo, IOrderItemRepo orderItemRepo)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
        }

        public async Task<bool> Handle(DeleteOrderItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _orderItemRepo.GetByIdAsync(request.OrderItemId);
            if (item == null) return false;
            var order = await _orderRepo.GetOrderByIdAsync(item.OrderId);

            // Check if order can be modified
            if (order.Status == OrderStatus.Processing)
                throw new BusinessException("Can't delete order item after Placing");
            _orderItemRepo.Delete(item);
            await _orderItemRepo.SaveAsync();

            order.OrderItems = order.OrderItems
            .Where(i => i.OrderItemId != request.OrderItemId)
            .ToList();

            order.TotalPrice = order.OrderItems.Sum(i => i.FinalPrice * i.Quantity);
            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
            return true;
        }
    }

}
