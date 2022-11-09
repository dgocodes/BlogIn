using BlogIn.Application.Blogs.Common;
using MediatR;

namespace BlogIn.Application.Blogs.Queries;
public record struct GetAllBlogsQuery() : IRequest<ICollection<BlogResponse?>>;
