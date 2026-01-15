using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class UpdateOrderSatusHandler : IRequestHandler<UpdateOrderSatusCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IProductRepository _productRepository;

        public UpdateOrderSatusHandler(IOrderRepo orderRepo,IProductRepository productRepository)
        {
            _orderRepo = orderRepo;
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(UpdateOrderSatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetOrderByIdAsync(request.OrderId);

            if (order == null) return false;
            // Handle stock restoration when order is cancelled
            if (request.Status == OrderStatus.Cancelled)
            {
                // Restore product quantities
                foreach (var orderItem in order.OrderItems)
                {
                    var product = await _productRepository.GetProductByIdAsync(orderItem.ProductId);
                    if (product != null)
                    {
                        product.Quantity += orderItem.Quantity;
                        _productRepository.Update(product);
                    }
                }
                await _productRepository.SaveAsync(); // Save restored quantities
            }
            order.Status = request.Status;
             _orderRepo.Update(order);
            await _orderRepo.SaveAsync();

            return true;
        }
    }

}
