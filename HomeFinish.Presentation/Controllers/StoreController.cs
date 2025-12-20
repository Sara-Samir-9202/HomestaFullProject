using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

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

        // GET: api/Store
        [HttpGet]
        public async Task<IActionResult> GetAllStores()
        {
            var stores = await _mediator.Send(new GetAllStoresQuery());
            return Ok(stores);
        }

        // GET: api/Store/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStoreById(int id)
        {
            var store = await _mediator.Send(new GetStoreByIdQuery(id));

            if (store == null)
                return NotFound(new { message = "المتجر غير موجود" });

            return Ok(store);
        }
       

        // GET: api/Store/{id}/products
        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetStoreWithProducts(int id)
        {
            var store = await _mediator.Send(new GetStoreWithProductsQuery(id));

            if (store == null)
                return NotFound(new { message = "المتجر غير موجود" });

            return Ok(store);
        }

        // GET: api/Store/search/{searchTerm}
        [HttpGet("search/{searchTerm}")]
        public async Task<IActionResult> SearchStores(string searchTerm)
        {
            var stores = await _mediator.Send(new SearchStoresQuery(searchTerm));
            return Ok(stores);
        }

        // POST: api/Store
        [HttpPost]
        public async Task<IActionResult> CreateStore([FromBody] CreateStoreDto dto)
        {
            var result = await _mediator.Send(new CreateStoreCommand(dto));
            return CreatedAtAction(nameof(GetStoreById), new { id = result.StoreId }, result);
        }

        // PUT: api/Store
        [HttpPut]
        public async Task<IActionResult> UpdateStore([FromBody] UpdateStoreDto dto)
        {
            var result = await _mediator.Send(new UpdateStoreCommand(dto));
            return Ok(result);
        }

        // DELETE: api/Store/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStore(int id)
        {
            var result = await _mediator.Send(new DeleteStoreCommand(id));

            if (result)
                return Ok(new { message = "تم حذف المتجر بنجاح" });

            return NotFound(new { message = "المتجر غير موجود" });
        }
    }
}

