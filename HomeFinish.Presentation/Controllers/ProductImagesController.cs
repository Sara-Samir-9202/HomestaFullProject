using HomeFinish.Application.ProductImage.Commands;
using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Application.ProductImage.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] ProductImageDto dto)
        {
            var result = await _mediator.Send(
                new ProductImageCommand(dto.ProductId, dto.Image)
            );

            return Ok(new { imageUrl = result });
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
    }
}