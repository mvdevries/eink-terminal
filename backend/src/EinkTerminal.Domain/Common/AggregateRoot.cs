using EinkTerminal.Domain.Events;

namespace EinkTerminal.Domain.Common;

public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot where TId : notnull
{
    private readonly List<IEvent> _events = [];

    public IReadOnlyCollection<IEvent> Events => _events;

    protected void Raise(IEvent @event) => _events.Add(@event);

    public void ClearEvents() => _events.Clear();
}
