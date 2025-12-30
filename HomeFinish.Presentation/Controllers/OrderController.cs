using HomeFinish.Application.Order.Commands;
using HomeFinish.Application.Order.Queries;
using HomeFinish.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [Authorize]
        [HttpGet("UserOrders")]
        public async Task<IActionResult> GetUserOrders(string userId)
        {
            //var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //if (userId == null)
            //    return Unauthorized("User not found");
            var response = await _mediator.Send(new GetUserOrdersQuery(userId));
            return Ok(response);
        }
        [Authorize]
        [HttpGet("OrderDetails")]
        public async Task<IActionResult> GetOrderDetails(int orderId, string userId)
        {
            // var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var response = await _mediator.Send(new GetOrderDetailsQuery(orderId, userId));
            if (response == null) return NotFound();
            return Ok(response);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateOrderCommand createOrder)
        {
            var response = await _mediator.Send(createOrder);
            return Ok(response);
        }
        [HttpPut("status")]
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
                return NotFound("false,Order item not found");

            return Ok("true,Delete succeeded");
        }


    }

}
