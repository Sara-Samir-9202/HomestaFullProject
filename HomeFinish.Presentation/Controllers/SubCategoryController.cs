using HomeFinish.Application.Category.Commands;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Application.SubCategory.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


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
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllSubCategoriesQuery());
            return Ok(result);
        }

        // GET api/subcategory/{id}
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetSubCategoryByIdQuery(id));
            return Ok(result);
        }
        // GET api/subcategory/by-category/{categoryId}
        [AllowAnonymous]
        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetSubCategoryByCategoryIdAsync(int categoryId)    
        {

            var result = await _mediator.Send(new GetSubCategoryByCategoryIdQuery(categoryId));
            return Ok(result);

        }
        // GET api/subcategory/by-Product/{productId}
        [AllowAnonymous]
        [HttpGet("by-product/{ProductId}")]
        public async Task<IActionResult> GetSubCategoryByProductIdAsync(int ProductId)
        {

            var result = await _mediator.Send(new GetSubCategoryByProductIdQuery(ProductId));
            return Ok(result);

        }

        // POST api/subcategory
        [Authorize(Roles = "Admin,seller")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Add([FromForm] SubCategoryCreateFormDto dto)
        {
            var createDto = new SubCategoryCreateDto
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                Price = dto.Price
            };

            if (dto.Image != null)
            {
                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);

                createDto.ImageBytes = ms.ToArray();
                createDto.ImageExtension = Path.GetExtension(dto.Image.FileName);
            }

            var command = new CreateSubCategoryCommand { Dto = createDto };
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        [Authorize(Roles = "Admin,seller")]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] SubCategoryUpdateFormDto dto)
        {
            var updateDto = new SubCategoryUpdateDto
            {
                Id = id,              
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            if (dto.Image != null)
            {
                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                updateDto.ImageBytes = ms.ToArray();
                updateDto.ImageExtension = Path.GetExtension(dto.Image.FileName);
            }

            var command = new UpdateSubCategoryCommand
            {
                Dto = updateDto
            };

            var result = await _mediator.Send(command);

            return Ok(result);
        }



        // DELETE api/subcategory/{id}
        [Authorize(Roles = "Admin,seller")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteSubCategoryCommand(id));
            return Ok(result);
        }
    }
}

