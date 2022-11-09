using BlogIn.Application.Blogs.Common;
using MediatR;

namespace BlogIn.Application.Users.Queries;
public record GetAllUsersQuery() : IRequest<ICollection<UserResponse?>>
{
}
