namespace EinkTerminal.Domain.Apps;

public readonly record struct AppSecretId(Guid Value)
{
    public static AppSecretId New() => new(Guid.CreateVersion7());
}
