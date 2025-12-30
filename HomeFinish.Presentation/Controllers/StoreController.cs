using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HomeFinish.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoreController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StoreController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ===========================
        // GET: api/Store
        // ===========================
        [HttpGet]
        public async Task<ActionResult<List<StoreListDto>>> GetAllStores()
        {
            var stores = await _mediator.Send(new GetAllStoresQuery());
            return Ok(stores);
        }

        // ===========================
        // GET: api/Store/{id}
        // ===========================
        [HttpGet("{id}")]
        public async Task<ActionResult<StoreDetailsDto>> GetStoreById(int id)
        {
            try
            {
                var store = await _mediator.Send(new GetStoreByIdQuery(id));
                return Ok(store);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ===========================
        // GET: api/Store/{id}/products
        // ===========================
        [HttpGet("{id}/products")]
        public async Task<ActionResult<StoreDetailsDto>> GetStoreWithProducts(int id)
        {
            try
            {
                var store = await _mediator.Send(new GetStoreWithProductsQuery(id));
                return Ok(store);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ===========================
        // GET: api/Store/search?searchTerm=xxx
        // ===========================
        [HttpGet("search")]
        public async Task<ActionResult<List<StoreListDto>>> SearchStores([FromQuery] string? searchTerm)
        {
            var stores = await _mediator.Send(new SearchStoresQuery(searchTerm));
            return Ok(stores);
        }

        // ===========================
        // GET: api/Store/my-stores
        // ===========================
        [HttpGet("my-stores")]
        [Authorize(Roles = "Seller")]
        public async Task<ActionResult<List<StoreListDto>>> GetMyStores()
        {
            var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var stores = await _mediator.Send(new GetStoresBySellerQuery(sellerId));
            return Ok(stores);
        }

        // ===========================
        // POST: api/Store
        // ===========================
        [HttpPost]
        [Authorize(Roles = "Seller")]
        public async Task<ActionResult<StoreDto>> CreateStore([FromBody] CreateStoreDto dto)
        {
            try
            {
                var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                var command = new CreateStoreCommand(dto, sellerId);
                var store = await _mediator.Send(command);

                return CreatedAtAction(
                    nameof(GetStoreById),
                    new { id = store.StoreId },
                    store
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // ===========================
        // PUT: api/Store/{id}
        // ===========================
        [HttpPut("{id}")]
        [Authorize(Roles = "Seller")]
        public async Task<ActionResult<StoreDto>> UpdateStore(int id, [FromBody] UpdateStoreDto dto)
        {
            if (id != dto.StoreId)
                return BadRequest(new { message = "Store ID mismatch" });

            try
            {
                var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var store = await _mediator.Send(new UpdateStoreCommand(dto, sellerId));
                return Ok(store);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ===========================
        // DELETE: api/Store/{id}
        // ===========================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> DeleteStore(int id)
        {
            try
            {
                var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var result = await _mediator.Send(new DeleteStoreCommand(id, sellerId));

                if (!result)
                    return NotFound(new { message = "المتجر غير موجود" });

                return Ok(new { message = "تم حذف المتجر بنجاح" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
