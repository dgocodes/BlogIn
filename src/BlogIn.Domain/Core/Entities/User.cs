using BlogIn.Domain.Primitives;

namespace BlogIn.Domain.Core.Entities;

public class User : Entity
{
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }

    public static User Create(string name, string email, string password) =>
        new() { Name = name, Email = email, Password = password };
}
