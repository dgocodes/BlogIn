using BlogIn.Domain.Common.Primitives;
using BlogIn.Domain.Core.Validators;
using ErrorOr;

namespace BlogIn.Domain.Core.Entities;

public class Blog : Entity
{
    public string Name { get; private set; }

    public Blog(string name)
    {
        Name = name;
        Validate(this, BlogValidator.Instance);
    }

    public static Blog Create(string name) => new(name);

    public void ChangeName(string name) 
    { 
        Name = name; 
        Validate(this, BlogValidator.Instance);
    }
}
