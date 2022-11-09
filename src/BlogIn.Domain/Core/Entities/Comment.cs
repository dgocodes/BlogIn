using BlogIn.Domain.Common.Primitives;

namespace BlogIn.Domain.Core.Entities;

public class Comment : Entity
{
    public string Description { get; private set; }
    public Guid UserId { get; private set; }
    public Guid PostId { get; private set; }
    public virtual Post Post { get; private set; }
    public virtual User User { get; private set; }

    public static Comment Create(string description, Guid userId, Guid postId) =>
        new() { Description = description, UserId = userId, PostId = postId };
}
