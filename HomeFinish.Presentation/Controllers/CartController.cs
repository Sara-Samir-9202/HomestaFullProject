using HomeFinish.Application.Cart.Commands;
using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Application.Cart.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HomeFinish.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private string GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("User is not authorized.");

            return userId;
        }

        // GET My Cart
        [HttpGet]
        public async Task<IActionResult> GetMyCart()
        {
            var cart = await _mediator.Send(new GetUserCartQuery());
            return Ok(cart);
        }

        // GET Items Count
        [HttpGet("count")]
        public async Task<IActionResult> GetCartItemsCount()
        {
            var count = await _mediator.Send(new GetCartItemsCountQuery());
            return Ok(new { count });
        }

        // GET Total Price
        [HttpGet("total")]
        public async Task<IActionResult> GetCartTotalPrice()
        {
            var total = await _mediator.Send(new GetCartTotalPriceQuery());
            return Ok(new { totalPrice = total });
        }

        // POST Add Item
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            var result = await _mediator.Send(new AddToCartCommand(dto.StoreProductId, dto.Quantity));
            if (result)
                return Ok(new { message = "Item added to cart successfully" });

            return BadRequest(new { message = "Failed to add item to cart" });
        }

        // PUT Update Cart Item
        [HttpPut("item")]
        public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemDto dto)
        {
            var result = await _mediator.Send(new UpdateCartItemCommand(dto.CartItemId, dto.Quantity));
            if (result)
                return Ok(new { message = "Item quantity updated successfully" });

            return NotFound(new { message = "Item not found in cart" });
        }

        // DELETE Remove Item
        [HttpDelete("item/{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var result = await _mediator.Send(new RemoveFromCartCommand(cartItemId));
            if (result)
                return Ok(new { message = "Item removed from cart successfully" });

            return NotFound(new { message = "Item not found in cart" });
        }

        // DELETE Clear Cart
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var result = await _mediator.Send(new ClearCartCommand());
            if (result)
                return Ok(new { message = "Cart cleared successfully" });

            return BadRequest(new { message = "Failed to clear cart" });
        }
    }
}

