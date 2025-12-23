using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Dtos;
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

            var result = await _mediator.Send(new GetSubCategoryByCategoryIdQuery(categoryId));
            return Ok(result);

        }
        // GET api/subcategory/by-Product/{productId}
        [HttpGet("by-product/{ProductId}")]
        public async Task<IActionResult> GetSubCategoryByProductIdAsync(int ProductId)
        {

            var result = await _mediator.Send(new GetSubCategoryByProductIdQuery(ProductId));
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
        
        public async Task<IActionResult> Update(
    int id,
    [FromForm] SubCategoryUpdateDto dto)
        {
            var command = new UpdateSubCategoryCommand
            {
                Id = id,
                Dto = dto
            };

            var result = await _mediator.Send(command);

            if (result == null)
                return NotFound();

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

