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

         
        [HttpGet("store/{storeId}")]
        public async Task<IActionResult> GetStoreProductsByStoreId(int storeId)
        {
            var query = new GetStoreProductsByStoreIdQuery(storeId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

         
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetStoresByProductId(int productId)
        {
            var query = new GetStoresByProductIdQuery { ProductId = productId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

         
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStoreProductById(int id)
        {
            var query = new GetStoreProductByIdQuery { StoreProductId = id };
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(new { message = "Store product not found" });

            return Ok(result);
        }

        
        [HttpPost]
        [Consumes("multipart/form-data")]  
        public async Task<IActionResult> CreateStoreProduct([FromForm] CreateStoreProductDto dto)
        {
            try
            {
                var command = new CreateStoreProductCommand { Dto = dto };
                var result = await _mediator.Send(command);

                return CreatedAtAction(
                    nameof(GetStoreProductById),
                    new { id = result.StoreProductId },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateStoreProduct(int id, [FromForm] UpdateStoreProductDto dto)
        {
            if (id != dto.StoreProductId)
                return BadRequest(new { message = "ID mismatch" });

            try
            {
                var command = new UpdateStoreProductCommand { Dto = dto };
                var result = await _mediator.Send(command);

                if (result == null)
                    return NotFound(new { message = "Store product not found" });

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStoreProduct(int id)
        {
            try
            {
                var command = new DeleteStoreProductCommand { StoreProductId = id };
                var result = await _mediator.Send(command);

                if (!result)
                    return NotFound(new { message = "Store product not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting", details = ex.Message });
            }
        }

         
        [HttpPost("with-details")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateStoreProductWithDetails([FromForm] CreateStoreProductWithDetailsDto dto)
        {
            try
            {
                
                var createDto = new CreateStoreProductDto
                {
                    StoreId = dto.StoreId,
                    ProductId = dto.ProductId,
                    ProductName = dto.ProductName,
                    Description = dto.Description,
                    Price = dto.Price,
                    Stock = dto.Stock,
                    DeliveryTime = dto.DeliveryTime,
                    CategoryId = dto.CategoryId,
                    SubCategoryId = dto.SubCategoryId,
                    Color = dto.Color,
                    Rating = dto.Rating,
                    Images = dto.Images
                };

                var command = new CreateStoreProductCommand { Dto = createDto };
                var result = await _mediator.Send(command);

                return CreatedAtAction(
                    nameof(GetStoreProductById),
                    new { id = result.StoreProductId },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        
        [HttpGet("{storeProductId}/images")]
        public async Task<IActionResult> GetStoreProductImages(int storeProductId)
        {
            var query = new GetStoreProductByIdQuery { StoreProductId = storeProductId };
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(new { message = "Store product not found" });

            return Ok(result.Images);
        }

        
        [HttpDelete("{storeProductId}/images/{imageId}")]
        public async Task<IActionResult> DeleteStoreProductImage(int storeProductId, int imageId)
        {
            try
            {
                
                var updateDto = new UpdateStoreProductDto
                {
                    StoreProductId = storeProductId,
                    ImageIdsToDelete = new List<int> { imageId },
                     
                    Price = 0,  
                    Stock = 0,
                    DeliveryTime = 1
                };

                var command = new UpdateStoreProductCommand { Dto = updateDto };
                await _mediator.Send(command);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }
    }
}