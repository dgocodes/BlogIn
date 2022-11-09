using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using ErrorOr;
using MediatR;

namespace BlogIn.Application.Blogs.Commands;

public class CreateBlogCommandHandler : IRequestHandler<CreateBlogCommand, ErrorOr<Guid>>
{
    private readonly IBlogRepository _blogRepository;

    public CreateBlogCommandHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
    {
        if (await _blogRepository.AnyAsync(x => x.Name == request.Name))
        {
            return Domain.Core.Errors.Errors.Blog.BlogAlreadyRegistred;
        }     

        var blog = Blog.Create(request.Name);

        if (blog.HasErrors)
            return blog.Errors;

        await _blogRepository.CreateAsync(blog);

        return blog.Id;
    }
}
