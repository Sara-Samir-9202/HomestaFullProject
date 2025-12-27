using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepository _cartRepo;
        public CreateOrderHandler(IOrderRepo orderRepo, ICartRepository cartRepo)
        {
            this._orderRepo = orderRepo;
            this._cartRepo = cartRepo;
        }
        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(request.UserId);
            if (cart == null || !cart.CartItems.Any())
                throw new Exception("Cart is Empty");
            var order = new HomeFinish.Domain.Entities.Order
            {
                UserId = request.UserId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                PaymentMethod = request.PaymentMethod,
                OrderItems = new List<OrderItem>()

            };
            foreach (var item in cart.CartItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }
            order.TotalPrice = order.OrderItems.Sum(i => i.UnitPrice * i.Quantity);
            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveAsync();
            cart.IsCheckedOut = true;
            await _cartRepo.ClearCartAsync(request.UserId);
            await _cartRepo.SaveAsync();
            return order.OrderId;
        }


    }
}
