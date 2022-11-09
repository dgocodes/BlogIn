using BlogIn.Domain.Core.Enum;
using ErrorOr;
using MediatR;

namespace BlogIn.Application.Users.Commands;

public record CreateUserCommand(string Name,
                                string Email,
                                string Password,
                                UserRole Role) : IRequest<ErrorOr<Guid>>
{
}
