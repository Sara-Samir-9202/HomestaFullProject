using HomeFinish.Application.Category.Commands;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Application.Category.Queries;
using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace Project.Api.Controllers.Category
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllCategoriesQuery());
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));
            return Ok(result);
        }

        [HttpGet("by-SubCategory/{SubCategoryId}")]
        public async Task<IActionResult> GetCategoryBySubCategoryIdAsync(int SubCategoryId)
        {
            var result = await _mediator.Send(new GetCategoryBySubCategoryIdQuery(SubCategoryId));

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromForm] CreateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
       
        [HttpPut("{id}")]

        public async Task<IActionResult> Update( int id,[FromForm] CategoryUpdateDto dto)
        {
            var command = new UpdateCategoryCommand
            {
                Id = id,
                Dto = dto
            };

            var result = await _mediator.Send(command);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand(id));
            return Ok(result);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string Keword)
        {
            var result = await _mediator.Send(new SearchCategoryQuery(Keword));
            return Ok(result);

        }

    }
}
