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

            _orderRepo.Delete(order);
            await _orderRepo.SaveAsync();
            return true;
        }
    }
}
