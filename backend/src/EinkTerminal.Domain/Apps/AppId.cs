namespace EinkTerminal.Domain.Apps;

public readonly record struct AppId(Guid Value)
{
    public static AppId New() => new(Guid.CreateVersion7());
}
