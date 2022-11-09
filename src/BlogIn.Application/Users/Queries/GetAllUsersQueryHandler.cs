using BlogIn.Application.Blogs.Common;
using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using MediatR;

namespace BlogIn.Application.Users.Queries;
public record GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, ICollection<UserResponse?>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<ICollection<UserResponse?>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync();

        return UserResponse.FromDomain(users);
    }
}
