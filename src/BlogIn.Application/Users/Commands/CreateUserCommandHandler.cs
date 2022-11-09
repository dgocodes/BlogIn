using BlogIn.Domain.Common.Interfaces;
using BlogIn.Domain.Core.Entities;
using BlogIn.Domain.Repositories;
using ErrorOr;
using MediatR;

namespace BlogIn.Application.Users.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ErrorOr<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashGenerator _passwordHashGenerator;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHashGenerator passwordHashGenerator)
    {
        _userRepository = userRepository;
        _passwordHashGenerator = passwordHashGenerator;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        _passwordHashGenerator.GeneratePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

        var user = User.Create(request.Name, request.Email, request.Role, passwordHash, passwordSalt);

        if (user.HasErrors)
            return user.Errors;

        await _userRepository.CreateAsync(user);

        return user.Id;
    }
}
