using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class CheckoutOrderHandler: IRequestHandler<CheckoutOrderCommand, bool>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepository _cartRepo;

        public CheckoutOrderHandler(
            IOrderRepo orderRepo,
            ICartRepository cartRepo)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
        }

        public async Task<bool> Handle(CheckoutOrderCommand request,CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                throw new Exception("Order not found");

            if (order.UserId != request.UserId)
                throw new Exception("Unauthorized access to order");

            if (order.Status != OrderStatus.Pending)
                throw new Exception("Order already checked out");

            //  Cash On Delivery 
            if (request.PaymentMethod != paymentMethod.CashOnDelivery)
                throw new Exception("Payment method not supported yet");

            // Update order
            order.PaymentMethod = paymentMethod.CashOnDelivery;
            order.Status = OrderStatus.Processing;

            // Clear cart
            var cart = await _cartRepo.GetCartByUserIdAsync(request.UserId);
            if (cart != null)
            {
                cart.IsCheckedOut = true;
                await _cartRepo.ClearCartAsync(request.UserId);
                await _cartRepo.SaveAsync();
            }

            await _orderRepo.SaveAsync();
            return true;
        }
    }

}
