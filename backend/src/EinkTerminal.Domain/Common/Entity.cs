namespace EinkTerminal.Domain.Common;

public abstract class Entity<TId> : IAuditable where TId : notnull
{
    public virtual TId Id { get; protected set; } = default!;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ModifiedAt { get; private set; }
}
