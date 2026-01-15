using System.Security.Claims;
using HomeFinish.Application.Order.Commands;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Application.Order.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        //  All Orders (All Stores)
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _mediator.Send(new GetAllOrdersQuery());
            return Ok(orders);
        }

        //Orders of specific Store
        [HttpGet("by-store/{storeId}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> GetOrdersByStore(int storeId)
        {
            var orders = await _mediator.Send(
                new GetOrdersByStoreIdQuery(storeId)
            );

            return Ok(orders);
        }

        [HttpGet("UserOrders")]
        public async Task<IActionResult> GetUserOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");
            var response = await _mediator.Send(new GetUserOrdersQuery(userId));
            return Ok(response);
        }
        [Authorize(Roles = "Admin,Seller,User")]
        [HttpGet("OrderDetails")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");
            var userRoles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
            var response = await _mediator.Send(new GetOrderDetailsQuery(orderId, userId,userRoles));
            if (response == null) return NotFound();
            return Ok(response);
        }
        
        [HttpPost("shipping")]
        public async Task<IActionResult> Shipping(ShippingOrderCommand shippingOrderCommand)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            shippingOrderCommand.UserId = userId; 

            var response = await _mediator.Send(shippingOrderCommand);
            return Ok(response);
        }
        

        [HttpPost("payment")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var command = new CheckoutOrderCommand
            {
                OrderId = dto.OrderId,
                UserId = userId,
                PaymentMethod = dto.PaymentMethod
            };

            var result = await _mediator.Send(command);
            return Ok(new
            {
                message = "Order Payment made successfully",
                success = result,
            });
        }
        [HttpPost("Create/Place")]
        public async Task<IActionResult> Create(CreateOrderCommand createOrder)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            createOrder.UserId = userId;

            var response = await _mediator.Send(createOrder);
            return Ok(new
            {
                OrderId = response,
                message = "Congratulation,Order placed successfully"
            });
        }
        [HttpPut("status")]
        [Authorize(Roles = "Admin,Seller")]
        public async Task<IActionResult> ChangeStatus(UpdateOrderSatusCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result)
                return NotFound("Order not found");
            return Ok("Update succeeded");
        }


        [HttpPut("item/update")]
        public async Task<IActionResult> UpdateItem(UpdateOrderItemQuantityCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Order Item not found");

            return Ok("Update succeeded");
        }

        [HttpDelete("item/{orderItemId}")]
        public async Task<IActionResult> DeleteItem(int orderItemId)
        {
            var result = await _mediator.Send(
                new DeleteOrderItemCommand { OrderItemId = orderItemId });
            if (!result)
                return NotFound("Order item not found");

            return Ok("Delete succeeded");
        }
        [Authorize(Roles = "Admin,Seller")]
        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            var result = await _mediator.Send(
                new DeleteOrderCommand { OrderId = orderId });
            if (!result)
                return NotFound("Order not found");

            return Ok("Soft Delete succeeded");
        }
    }

}
