using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HomeFinish.Application.Order.Commands.Handlers
{
    public class ShippingOrderHandler :  IRequestHandler<ShippingOrderCommand,int>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepository _cartRepo;
        UserManager<HomeFinish.Domain.Entities.User> _userManager;
        public ShippingOrderHandler(IOrderRepo orderRepo, ICartRepository cartRepo, UserManager<HomeFinish.Domain.Entities.User> userManager)
        {
            _orderRepo = orderRepo;
            _userManager = userManager;
            _cartRepo = cartRepo;
        }
        public async Task<int> Handle(
        ShippingOrderCommand request,
        CancellationToken cancellationToken)
        {
            // see if user add items to cart
            var cart = await _cartRepo.GetCartByUserIdAsync(request.UserId);
            if(cart == null || !cart.CartItems.Any())
                throw new BusinessException("Your cart is empty. Please add items before checkout.");

            var order = await _orderRepo.GetPendingOrderByUserIdAsync(request.UserId);

            if (order == null)
            {
                // Create ONLY ONCE
                order = new HomeFinish.Domain.Entities.Order
                {
                    UserId = request.UserId,
                    Status = OrderStatus.Pending,
                    OrderDate = DateTime.UtcNow,
                    OrderItems = new List<OrderItem>()
                };

                foreach (var item in cart.CartItems)
                {
                    decimal originalPrice = item.UnitPrice;
                    int discountPercentage = item.Product?.Discount ?? 0;
                    decimal discountedPrice = originalPrice;
                    if (discountPercentage > 0)
                    {
                        discountedPrice -= originalPrice * discountPercentage / 100;
                    }
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        OriginalPrice = originalPrice,
                        DiscountPercentage = discountPercentage, // 10%
                        FinalPrice = discountedPrice,             
                        ProductColor = item.Color?.Color,

                       
                    });
                }

                order.TotalPrice = order.OrderItems.Sum(oi => oi.FinalPrice * oi.Quantity);
                await _orderRepo.AddAsync(order);
            }

            // 3️ Update shipping info
            order.FirstName = request.Info.FirstName;
            order.LastName = request.Info.LastName;
            order.Email = request.Info.Email;
            order.Address = request.Info.Address;
            order.Phone = request.Info.Phone;
            order.City = request.Info.City;
            order.Country = request.Info.Country;
            order.ZipCode = request.Info.ZipCode;
             
            await _orderRepo.SaveAsync();
            return order.OrderId;
        }
    }

}
