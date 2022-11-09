using BlogIn.Domain.Common.Primitives;

namespace BlogIn.Domain.Core.Entities;

public class Post : Entity
{    
    public string Description { get; private set; }
    public DateTime Date { get; private set; }
    public Guid UserId { get; private set; }
    public Guid BlogId { get; private set; }
    public virtual Blog Blog { get; private set; }
    public virtual User User { get; private set; }

    public static Post Create(string description, Guid userId, Guid blogId) =>
        new() { Description = description, Date = DateTime.Now, UserId = userId, BlogId = blogId };
}
