using ErrorOr;

namespace BlogIn.Domain.Core.Errors;
public static partial class Errors
{
    public static class Application
    {
        public static Error NotFound(string name) => Error.NotFound($"{name}.NotFound", $"{name} not found");
    }

    public static class Users
    {
    }

    public static class Blog
    {
        public static Error BlogAlreadyRegistred => Error.Validation("BlogAlreadyRegistred", $"Blog already registered");
    }
}