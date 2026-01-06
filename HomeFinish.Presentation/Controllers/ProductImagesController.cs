using HomeFinish.Application.ProductImage.Commands;
using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Application.ProductImage.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImagesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductImagesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Seller,Admin")]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] ProductImageCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetImagesByProduct(int productId)
        {
            var result = await _mediator.Send(new GetProductImagesQuery(productId));
            return Ok(result);
        }

        [HttpDelete("{productImageId}")]
        public async Task<IActionResult> DeleteImage(int productImageId)
        {
            var result = await _mediator.Send(new DeleteProductImageCommand(productImageId));
            return Ok(result);
        }
        [Authorize(Roles = "Seller,Admin")]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateImage([FromForm] UpdateProductImageCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

    }
}
