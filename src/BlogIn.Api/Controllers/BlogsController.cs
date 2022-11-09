using BlogIn.Application.Blogs.Commands;
using BlogIn.Application.Blogs.Common;
using BlogIn.Application.Blogs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlogIn.Api.Controllers;

[Route("api/[controller]")]
public class BlogsController : BaseApiController
{
    public BlogsController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var query = new GetAllBlogsQuery();

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var query = new GetBlogByIdQuery(id);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] BlogRequest request)
    {
        var command = new CreateBlogCommand(request.Name);

        var result = await _mediator.Send(command);

        return result.Match(blog => CreatedAtAction(nameof(Get), new { id = result }, command),
                            Problem);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] BlogRequest request)
    {
        var command = new UpdateBlogCommand(id, request.Name);

        var result = await _mediator.Send(command);

        return result.Match(blog => Ok(blog),
                            Problem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteBlogByIdCommand(id);

        var result = await _mediator.Send(command);

        return result.Match(blog => Ok(blog),
                            Problem);
    }
}
