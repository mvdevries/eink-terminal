namespace EinkTerminal.Domain.Apps;

public readonly record struct AppDataCacheId(Guid Value)
{
    public static AppDataCacheId New() => new(Guid.CreateVersion7());
}
