using BlogIn.Domain.Primitives;

namespace BlogIn.Domain.Core.Entities;

public class Blog : Entity
{
    public string Name { get; private set; }

    public static Blog Create(string name) =>
        new() { Id = Guid.NewGuid(), Name = name };
}
