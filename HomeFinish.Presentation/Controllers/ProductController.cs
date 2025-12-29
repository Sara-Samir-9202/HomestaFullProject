using HomeFinish.Application.Order.Commands;
using HomeFinish.Application.Order.Queries;
using HomeFinish.Application.Product.Commands;
using HomeFinish.Application.Product.DTOs;
using HomeFinish.Application.Product.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
        [Authorize(Roles = "User")]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(ProductDTO dto)
        {
            var response = await _mediator.Send(new CreateProductCommand(dto));
            return Ok(response);
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update(int id, ProductDTO dto)
        {
            var response = await _mediator.Send(new UpdateProductCommand(id,dto));
            return Ok(response);
        }
        [HttpDelete("Delete")]
        public async Task<bool> Delete(int productId)
        {
            var response = await _mediator.Send(new DeleteProductCommand (productId));
            return response;
        }
        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var response = await _mediator.Send(new GetAllProductQuery());
            return Ok(response);
        }
        [HttpGet("GetProductById/{id}")]
        public async Task<ProductDTO> GetProductById(int id)
        {
            var response = await _mediator.Send(new GetProductByIdQuery(id));
            return response;
        }
    }
}
