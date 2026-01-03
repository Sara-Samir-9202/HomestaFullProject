using HomeFinish.Application.Cart.Commands;
using HomeFinish.Application.Cart.DTOs;
using HomeFinish.Application.Cart.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HomeFinish.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? throw new UnauthorizedAccessException("User not authenticated");
        }

     
        [HttpGet]
        [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<CartDto>> GetCart()
        {
            var userId = GetUserId();
            var query = new GetUserCartQuery(userId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

    
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CartDto>> GetCartById(int id)
        {
            var userId = GetUserId();
            var query = new GetCartByIdQuery(id, userId);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(new { message = "Cart not found" });

            return Ok(result);
        }

        
        /// GET: api/Cart/items
    
        [HttpGet("items")]
        [ProducesResponseType(typeof(List<CartItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CartItemDto>>> GetCartItems()
        {
            var userId = GetUserId();
            var query = new GetCartItemsQuery(userId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/Cart/items/{id}
      
        [HttpGet("items/{id}")]
        [ProducesResponseType(typeof(CartItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CartItemDto>> GetCartItemById(int id)
        {
            var userId = GetUserId();
            var query = new GetCartItemByIdQuery(id, userId);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(new { message = "Cart item not found" });

            return Ok(result);
        }

        /// GET: api/Cart/count
        
        [HttpGet("count")]
        [ProducesResponseType(typeof(CartCountDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<CartCountDto>> GetCartCount()
        {
            var userId = GetUserId();
            var query = new GetCartItemsCountQuery(userId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

 
        /// GET: api/Cart/total

        [HttpGet("total")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetCartTotal()
        {
            var userId = GetUserId();
            var query = new GetCartTotalQuery(userId);
            var total = await _mediator.Send(query);
            return Ok(new { total });
        }

        

       
        /// GET: api/Cart/suggested
   
        [HttpGet("suggested")]
        [ProducesResponseType(typeof(List<SuggestedProductDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SuggestedProductDto>>> GetSuggestedProducts([FromQuery] int count = 6)
        {
            var userId = GetUserId();
            var query = new GetSuggestedProductsQuery(userId, count);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// GET: api/Cart/exists
    
        [HttpGet("exists")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult> CheckCartExists()
        {
            var userId = GetUserId();
            var query = new CheckCartExistsQuery(userId);
            var exists = await _mediator.Send(query);
            return Ok(new { exists });
        }

        /// GET: api/Cart/check-product/{productId}
  
        [HttpGet("check-product/{productId}")]
        [ProducesResponseType(typeof(ProductInCartDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ProductInCartDto>> CheckProductInCart(int productId)
        {
            var userId = GetUserId();
            var query = new CheckProductInCartQuery(userId, productId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

     
        /// POST: api/Cart/add
       
        [HttpPost("add")]
        [ProducesResponseType(typeof(AddToCartResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AddToCartResponseDto>> AddToCart([FromBody] AddToCartDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            var command = new AddToCartCommand
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };

            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        /// PUT: api/Cart/update
    
        [HttpPut("update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateCartItem([FromBody] UpdateCartItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            var command = new UpdateCartItemCommand
            {
                UserId = userId,
                CartItemId = dto.CartItemId,
                Quantity = dto.Quantity
            };

            var success = await _mediator.Send(command);

            if (!success)
                return NotFound(new { message = "Cart item not found or insufficient stock" });

            return Ok(new { message = "Cart item updated successfully" });
        }

        /// DELETE: api/Cart/remove/{cartItemId}
   
        [HttpDelete("remove/{cartItemId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> RemoveFromCart(int cartItemId)
        {
            var userId = GetUserId();
            var command = new RemoveFromCartCommand
            {
                UserId = userId,
                CartItemId = cartItemId
            };

            var success = await _mediator.Send(command);

            if (!success)
                return NotFound(new { message = "Cart item not found" });

            return Ok(new { message = "Item removed from cart successfully" });
        }

        /// DELETE: api/Cart/clear
      
        [HttpDelete("clear")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> ClearCart()
        {
            var userId = GetUserId();
            var command = new ClearCartCommand { UserId = userId };
            var success = await _mediator.Send(command);

            if (!success)
                return BadRequest(new { message = "Failed to clear cart" });

            return Ok(new { message = "Cart cleared successfully" });
        }

        /// POST: api/Cart/checkout/{cartId}
     
        [HttpPost("checkout/{cartId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CheckoutCart(int cartId)
        {
            var userId = GetUserId();
            var command = new CheckoutCartCommand
            {
                UserId = userId,
                CartId = cartId
            };

            var success = await _mediator.Send(command);

            if (!success)
                return BadRequest(new { message = "Failed to checkout cart" });

            return Ok(new { message = "Cart checked out successfully" });
        }
    }
}