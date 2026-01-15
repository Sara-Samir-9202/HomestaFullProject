using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HomeFinish.Application.User.Commands;
using HomeFinish.Application.User.Queries;
using HomeFinish.Application.User.DTOs; 

namespace HomeFinish.Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _environment;

    public UserController(IMediator mediator, IWebHostEnvironment environment)
    {
        _mediator = mediator;
        _environment = environment;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserGetDTO>>> GetAll()
    {
        var query = new GetAllUsersQuery();
        var users = await _mediator.Send(query);
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserGetDTO>> GetById(string id)
    {
        var query = new GetUserByIdQuery { Id = id };
        var user = await _mediator.Send(query);
        if (user == null) return NotFound();
        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserGetDTO>> Create([FromForm] UserCreateDTO dto)
    {
        var command = new CreateUserCommand
        {
            Dto = dto,
            WebRootPath = _environment.WebRootPath
        };
        var user = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserGetDTO>> Update(string id, [FromForm] UserUpdateDTO dto)
    {
        var command = new UpdateUserCommand
        {
            Id = id,
            Dto = dto,
            WebRootPath = _environment.WebRootPath
        };
        var user = await _mediator.Send(command);
        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var command = new DeleteUserCommand { Id = id };
        var deleted = await _mediator.Send(command);
        if (!deleted) return NotFound();
        return NoContent();
    }
}