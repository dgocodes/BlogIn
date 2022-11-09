using BlogIn.Application.Blogs.Queries;
using BlogIn.Application.Users.Commands;
using BlogIn.Application.Users.Common;
using BlogIn.Application.Users.Queries;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BlogIn.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UsersController : BaseApiController
{
    public UsersController(IMediator mediator) : base(mediator)
    {
    }

    // GET: api/<UsersController>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var query = new GetAllUsersQuery();

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // GET api/<UsersController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
        return "value";
    }

    // POST api/<UsersController>
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] UserRequest request)
    {
        var command = new CreateUserCommand(request.Name, request.Email, request.Password, request.Role);

        var result = await _mediator.Send(command);

        return result.Match(_ => CreatedAtAction(nameof(Get), new { id = result }, command),
                            Problem);
    }

    // PUT api/<UsersController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<UsersController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}
