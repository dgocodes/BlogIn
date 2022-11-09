using ErrorOr;
using MediatR;

namespace BlogIn.Application.Blogs.Commands;

public record struct UpdateBlogCommand(Guid Id, string Name) : IRequest<ErrorOr<bool>>;