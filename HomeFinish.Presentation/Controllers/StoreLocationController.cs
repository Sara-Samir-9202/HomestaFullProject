using HomeFinish.Application.StoreLocation.Commands;
using HomeFinish.Application.StoreLocation.DTOs;
using HomeFinish.Application.StoreLocation.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreLocationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StoreLocationController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllStoreLocationsQuery());
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<StoreLocationDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetStoreLocationByIdQuery { LocationId = id });
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpPost]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> Create(CreateStoreLocationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _mediator.Send(new CreateStoreLocationCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> Update(int id, UpdateStoreLocationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _mediator.Send(new UpdateStoreLocationCommand(id, dto));
            if (!success) return NotFound();
            return Ok("Update succeeded");
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _mediator.Send(new DeleteStoreLocationCommand(id));
                if (!success) return NotFound();
                return Ok("Delete succeeded");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while deleting the store location");
            }
        }


    }
    
}
