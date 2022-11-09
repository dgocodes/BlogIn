using BlogIn.Application.Blogs.Common;
using BlogIn.Domain.Repositories;
using MediatR;

namespace BlogIn.Application.Blogs.Queries;
internal class GetBlogByIdQueryHandler : IRequestHandler<GetBlogByIdQuery, BlogResponse?>
{
    private readonly IBlogRepository _blogRepository;

    public GetBlogByIdQueryHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    public async Task<BlogResponse?> Handle(GetBlogByIdQuery request, CancellationToken cancellationToken)
    {
        var blog = await _blogRepository.GetByIdAsync(request.Id);

        return BlogResponse.FromDomain(blog);
    }
}
