using HomeFinish.Application.Category.Commands;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Application.Category.Queries;
using HomeFinish.Application.Category.Services;
using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Dtos;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace Project.Api.Controllers.Category
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly CategoryService _service;
        public CategoryController(IMediator mediator, CategoryService service)
        {
            _mediator = mediator;
            _service = service;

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

        [Authorize(Roles = "Admin,Seller")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Add([FromForm] CategoryCreateFormDto dto)
        {
            // تحويل الصورة لبايتات
            var createDto = new CategoryCreateDto
            {
                Name = dto.Name,

            };

            if (dto.Image != null)
            {
                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                createDto.ImageBytes = ms.ToArray();
                createDto.ImageExtension = Path.GetExtension(dto.Image.FileName);
            }

            var command = new CreateCategoryCommand { Dto = createDto };
            var result = await _mediator.Send(command);

            return Ok(result); // هنا result.ImagePath هيكون مسار الصورة
        }

        [Authorize(Roles = "Admin,Seller")]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] CategoryUpdateFormDto dto)
        {
            var updateDto = new CategoryUpdateDto
            {
                Id = id,       // ← مهم جدًا
                Name = dto.Name,
            };

            if (dto.Image != null)
            {
                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                updateDto.ImageBytes = ms.ToArray();
                updateDto.ImageExtension = Path.GetExtension(dto.Image.FileName);
            }

            var command = new UpdateCategoryCommand
            {
                Id = id,        // ← تمرير الـ Id هنا كمان (اختياري لو الـ Handler بيستخدمه)
                Dto = updateDto
            };

            var result = await _mediator.Send(command);

            return Ok(result);
        }
        [Authorize(Roles = "Admin,Seller")]

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand(id));
            return Ok(result);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string Keyword)
        {
            var result = await _mediator.Send(new SearchCategoryQuery(Keyword));
            return Ok(result);

        }


    }
}