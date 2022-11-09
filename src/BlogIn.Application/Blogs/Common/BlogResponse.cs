using BlogIn.Domain.Core.Entities;

namespace BlogIn.Application.Blogs.Common;

public record struct BlogResponse(Guid Id, string Name)
{
    public static BlogResponse? FromDomain(Blog? blog) 
    {
        if (blog is null)
            return null;

        return new()
        {
            Id = blog.Id,
            Name = blog.Name,
        };
    }

    public static ICollection<BlogResponse?> FromDomain(IEnumerable<Blog> blogs)
    {
        if (blogs is null)
            return Enumerable.Empty<BlogResponse?>().ToList();

        return blogs.Select(FromDomain).ToList();
    }
}
