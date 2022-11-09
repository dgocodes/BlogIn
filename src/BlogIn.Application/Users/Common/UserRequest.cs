using BlogIn.Domain.Core.Enum;

namespace BlogIn.Application.Users.Common;
public record UserRequest(string Name, string Email, string Password, UserRole Role)
{
}
