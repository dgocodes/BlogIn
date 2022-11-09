using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using ErrorOr;
using MediatR;

namespace BlogIn.Application.Blogs.Commands;

public class UpdateBlogCommandHandler : IRequestHandler<UpdateBlogCommand, ErrorOr<bool>>
{
    private readonly IBlogRepository _blogRepository;

    public UpdateBlogCommandHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    public async Task<ErrorOr<bool>> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
    {
        if (await _blogRepository.GetByIdAsync(request.Id) is not Blog blog)
        {
            return Domain.Core.Errors.Errors.Application.NotFound($"BlogId {request.Id}");
        }

        blog.ChangeName(request.Name);

        if (blog.HasErrors)
            return blog.Errors;

        await _blogRepository.UpdateAsync(blog);

        return true;
    }
}