using BlogIn.Domain.Common.Primitives;
using BlogIn.Domain.Core.Enum;
using BlogIn.Domain.Core.Validators;

namespace BlogIn.Domain.Core.Entities;

public class User : Entity
{
    public User(string name, string email, UserRole role, byte[] passwordHash, byte[] passwordSalt)
    {
        Name = name;
        Email = email;
        Role = role;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;

        Validate(this, UserValidator.Instance);
    }

    public string Name { get; private set; }
    public string Email { get; private set; }
    public UserRole Role {get; private set; }
    public byte[] PasswordHash { get; private set; }
    public byte[] PasswordSalt { get; private set; }

    public static User Create(string name, string email, UserRole role, byte[] passwordHash, byte[] passwordSalt) =>
        new(name, email, role, passwordHash, passwordSalt);
}
