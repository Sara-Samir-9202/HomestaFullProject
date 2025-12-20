using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Application.StoreProduct.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HomeFinish.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoreProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StoreProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/StoreProduct/store/{storeId}
        [HttpGet("store/{storeId}")]
        public async Task<IActionResult> GetStoreProductsByStoreId(int storeId)
        {
            var query = new GetStoreProductsByStoreIdQuery { StoreId = storeId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/StoreProduct/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStoreProductById(int id)
        {
            var query = new GetStoreProductByIdQuery { StoreProductId = id };
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(new { message = "Store product not found" });

            return Ok(result);
        }

        // POST: api/StoreProduct
        [HttpPost]
        public async Task<IActionResult> CreateStoreProduct([FromBody] CreateStoreProductDto dto)
        {
            var command = new CreateStoreProductCommand { Dto = dto };
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetStoreProductById), new { id = result.StoreProductId }, result);
        }

        // PUT: api/StoreProduct/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStoreProduct(int id, [FromBody] UpdateStoreProductDto dto)
        {
            if (id != dto.StoreProductId)
                return BadRequest(new { message = "ID mismatch" });

            var command = new UpdateStoreProductCommand { Dto = dto };
            var result = await _mediator.Send(command);

            if (result == null)
                return NotFound(new { message = "Store product not found" });

            return Ok(result);
        }

        // DELETE: api/StoreProduct/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStoreProduct(int id)
        {
            var command = new DeleteStoreProductCommand { StoreProductId = id };
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound(new { message = "Store product not found" });

            return NoContent();
        }
    }
}