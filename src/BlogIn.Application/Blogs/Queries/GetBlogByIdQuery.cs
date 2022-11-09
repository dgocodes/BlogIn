using BlogIn.Application.Blogs.Common;
using MediatR;

namespace BlogIn.Application.Blogs.Queries;
public record struct GetBlogByIdQuery(Guid Id) : IRequest<BlogResponse?>;
