namespace BlogIn.Domain.Common.Primitives;

public abstract class Entity : NotifiableObject
{
    public Guid Id { get; protected set; }

    public bool Active { get; private set; } = true;

    public void Activate() => Active = true;

    public void Deactive() => Active = false;
}
