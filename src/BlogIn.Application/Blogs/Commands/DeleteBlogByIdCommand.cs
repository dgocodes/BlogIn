using ErrorOr;
using MediatR;

namespace BlogIn.Application.Blogs.Commands;
public record struct DeleteBlogByIdCommand(Guid Id) : IRequest<ErrorOr<bool>>
{
}
