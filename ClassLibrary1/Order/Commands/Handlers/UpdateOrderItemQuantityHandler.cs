using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class UpdateOrderItemQuantityHandler : IRequestHandler<UpdateOrderItemQuantityCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IOrderItemRepo _orderItemRepo;
        private readonly IProductRepository _productRepository;

        public UpdateOrderItemQuantityHandler(IOrderRepo orderRepo, IOrderItemRepo orderItemRepo, IProductRepository productRepository)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;            _productRepository = productRepository;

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
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
                throw new Exception("Product not found");

            if (product.Quantity < request.Quantity)
                throw new Exception($"Insufficient stock. Only {product.Quantity} items available");

            item.Quantity = request.Quantity;


            order.TotalPrice = order.OrderItems.Sum(i => i.FinalPrice * i.Quantity);

            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
            return true;
        }
    }

}
