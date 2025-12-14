using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class UpdateOrderSatusHandler : IRequestHandler<UpdateOrderSatusCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;

        public UpdateOrderSatusHandler(IOrderRepo orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<bool> Handle(UpdateOrderSatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetByIdAsync(request.OrderId);

            if (order == null) return false;

            order.Status = request.Status;
             _orderRepo.Update(order);
            await _orderRepo.SaveAsync();

            return true;
        }
    }

}
