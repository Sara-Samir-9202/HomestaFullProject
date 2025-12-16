using HomeFinish.Application.Order.Commands;
using HomeFinish.Application.Order.Queries;
using HomeFinish.Application.Product.Commands;
using HomeFinish.Application.Product.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateProductCommand productCommand)
        {
            var response = await _mediator.Send(productCommand);
            return Ok(response);
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update(UpdateProductCommand productCommand)
        {
            var response = await _mediator.Send(productCommand);
            return Ok(response);
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(DeleteProductCommand productCommand)
        {
            var response = await _mediator.Send(productCommand);
            return Ok(response);
        }
        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var response = await _mediator.Send(new GetAllProductQuery());
            return Ok(response);
        }
        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var response = await _mediator.Send(new GetProductByIdQuery(id));
            return Ok(response);
        }
    }
}
