using BlogIn.Domain.Core.Entities;

namespace BlogIn.Application.Blogs.Common;

public record struct UserResponse(Guid Id, string Name, string Email, string Role)
{
    public static UserResponse? FromDomain(User? user) 
    {
        if (user is null)
            return null;

        return new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString(),
        };
    }

    public static ICollection<UserResponse?> FromDomain(IEnumerable<User> users)
    {
        if (users is null)
            return Enumerable.Empty<UserResponse?>().ToList();

        return users.Select(FromDomain).ToList();
    }
}
