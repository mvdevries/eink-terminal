namespace EinkTerminal.Domain.Common;

public interface IAuditable
{
    DateTimeOffset CreatedAt { get; }

    DateTimeOffset ModifiedAt { get; }
}
