using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using ErrorOr;
using MediatR;

namespace BlogIn.Application.Blogs.Commands;
public record struct DeleteBlogByIdCommandHandler : IRequestHandler<DeleteBlogByIdCommand, ErrorOr<bool>>
{
    private readonly IBlogRepository _blogRepository;

    public DeleteBlogByIdCommandHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    public async Task<ErrorOr<bool>> Handle(DeleteBlogByIdCommand request, CancellationToken cancellationToken)
    {
        if (await _blogRepository.GetByIdAsync(request.Id) is not Blog blog)
        {
            return Domain.Core.Errors.Errors.Application.NotFound($"BlogId {request.Id}");
        }

        await _blogRepository.DeleteAsync(blog);
        return true;
    }
}
