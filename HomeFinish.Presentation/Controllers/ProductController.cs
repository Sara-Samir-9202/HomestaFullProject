using HomeFinish.Application.Product.Commands;
using HomeFinish.Application.Product.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = "Seller,Admin")]
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateProductDTO dto)
    {
        var response = await _mediator.Send(new CreateProductCommand(dto));
        return Ok(response);
    }

    [Authorize(Roles = "Seller,Admin")]
    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateProductDTO dto)
    {
        var response = await _mediator.Send(new UpdateProductCommand(id, dto));
        return Ok(response);
    }

    [HttpDelete("Delete/{productId}")]
    public async Task<IActionResult> Delete(int productId)
    {
        var response = await _mediator.Send(new DeleteProductCommand(productId));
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
