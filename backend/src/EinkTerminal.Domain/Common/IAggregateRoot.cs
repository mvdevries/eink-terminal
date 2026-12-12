using EinkTerminal.Domain.Events;

namespace EinkTerminal.Domain.Common;

public interface IAggregateRoot
{
    IReadOnlyCollection<IEvent> Events { get; }

    void ClearEvents();
}
