using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Project.Api.Controllers.SubCategory
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubCategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubCategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET api/subcategory
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllSubCategoriesQuery());
            return Ok(result);
        }

        // GET api/subcategory/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetSubCategoryByIdQuery(id));
            return Ok(result);
        }
        // GET api/subcategory/by-category/{categoryId}
        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetSubCategoryByCategoryIdAsync(int categoryId)    
        {

            var result = await _mediator.Send(new GetSubCategorybyCategoryIdQuery(categoryId));
            return Ok(result);

        }
        // GET api/subcategory/by-Product/{productId}
        [HttpGet("by-product/{productId}")]
        public async Task<IActionResult> GetSubCategoryByProductIdAsync(int ProductId)
        {

            var result = await _mediator.Send(new GetSubCategorybyCategoryIdQuery(ProductId));
            return Ok(result);

        }

        // POST api/subcategory
        [HttpPost]
        public async Task<IActionResult> Add([FromForm] CreateSubCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // PUT api/subcategory/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateSubCategoryCommand command)
        {
            command.Dto.SubCategoryId = id; // نفترض إن الـ DTO فيه SubCategoryId
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // DELETE api/subcategory/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteSubCategoryCommand(id));
            return Ok(result);
        }
    }
}

