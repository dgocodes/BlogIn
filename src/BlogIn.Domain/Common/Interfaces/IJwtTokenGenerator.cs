using BlogIn.Domain.Core.Entities;

namespace BlogIn.Domain.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GeneratorToken(User user);
}