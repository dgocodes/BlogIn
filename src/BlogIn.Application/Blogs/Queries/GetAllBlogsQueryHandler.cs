using BlogIn.Application.Blogs.Common;
using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using MediatR;

namespace BlogIn.Application.Blogs.Queries;
public class GetAllBlogsQueryHandler : IRequestHandler<GetAllBlogsQuery, ICollection<BlogResponse?>>
{
    private readonly IBlogRepository _blogRepository;

    public GetAllBlogsQueryHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    public async Task<ICollection<BlogResponse?>> Handle(GetAllBlogsQuery request, CancellationToken cancellationToken)
    {
       var blogs = await _blogRepository.GetAllAsync();

        return BlogResponse.FromDomain(blogs);
    }
}
