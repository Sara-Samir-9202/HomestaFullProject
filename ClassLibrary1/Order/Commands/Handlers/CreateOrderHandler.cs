using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepository;
        public CreateOrderHandler(IOrderRepo orderRepo, ICartRepository cartRepo, IProductRepository productRepository)
        {
            this._orderRepo = orderRepo;
            this._cartRepo = cartRepo;
            _productRepository = productRepository;
        }
        // place order
        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            
            var order = await _orderRepo.GetPendingOrderByUserIdAsync(request.UserId);

            if (order == null)
                throw new BusinessException("Order not found");

            if (!order.OrderItems.Any())
                throw new BusinessException("Your cart is empty. Please add products first");
            if (order.PaymentMethod == null)
                throw new BusinessException("Please complete payment before placing the order");
            foreach (var orderItem in order.OrderItems)
            {
                var product = await _productRepository.GetProductByIdAsync(orderItem.ProductId);
                if (product == null)
                    throw new BusinessException($"Product {orderItem.ProductId} not found");
                if (product.Quantity < orderItem.Quantity)
                    throw new BusinessException($"Sorry, {product.Name} is out of stock. Please update your cart.");
                // Decrease stock
                product.Quantity -= orderItem.Quantity;
                _productRepository.Update(product);
            }
            order.Status = OrderStatus.Processing;
            var cart = await _cartRepo.GetCartByUserIdAsync(request.UserId);
            if (cart != null)
            {
                cart.IsCheckedOut = true;
                await _cartRepo.ClearCartAsync(request.UserId);
                await _cartRepo.SaveAsync();
            }
            await _productRepository.SaveAsync();
            await _orderRepo.SaveAsync();
            return order.OrderId;
        }


    }
}
