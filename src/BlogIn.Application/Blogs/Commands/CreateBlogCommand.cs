using ErrorOr;
using MediatR;

namespace BlogIn.Application.Blogs.Commands;

public record struct CreateBlogCommand(string Name) : IRequest<ErrorOr<Guid>>;