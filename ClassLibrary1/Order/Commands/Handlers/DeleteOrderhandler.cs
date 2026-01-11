using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class DeleteOrderhandler : IRequestHandler<DeleteOrderCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IOrderItemRepo _orderItemRepo;

        public DeleteOrderhandler(IOrderRepo orderRepo, IOrderItemRepo orderItemRepo)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
        }

        public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetOrderByIdAsync(request.OrderId);
            if (order == null) return false;

            bool isDeleted = await _orderRepo.DeleteAsync(order.OrderId);
            if(isDeleted)
            {
                await _orderRepo.SaveAsync();
                return true;
            }
            return false;
                
        }
    }
}
