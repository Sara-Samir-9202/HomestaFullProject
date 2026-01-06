using AutoMapper;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class CheckoutOrderHandler: IRequestHandler<CheckoutOrderCommand, OrderDetailsResponseDto>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IMapper _mapper;

        public CheckoutOrderHandler(
            IOrderRepo orderRepo,
            ICartRepository cartRepo,
            IMapper mapper)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
            _mapper = mapper;
        }

        public async Task<OrderDetailsResponseDto> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                throw new BusinessException("Order not found");

            if (!order.OrderItems.Any())
                throw new BusinessException("Your cart is empty. Please add products first");
            if (order.Phone == null || order.City == null)
                throw new BusinessException("Shipping information is missing");

            if (order.Status != OrderStatus.Pending)
                throw new BusinessException("Order already checked out");

            //  Cash On Delivery 
            if (request.PaymentMethod == null)
                throw new BusinessException("Payment method required");

            // Update order
            
            order.PaymentMethod = request.PaymentMethod;
            await _orderRepo.SaveAsync();
            var orderDetails = await _orderRepo.GetOrderDetailsAsync(request.OrderId, request.UserId);
            var result = _mapper.Map<OrderDetailsResponseDto>(orderDetails);
            return result;
        }
    }

}
