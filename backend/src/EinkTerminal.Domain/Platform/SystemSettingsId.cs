namespace EinkTerminal.Domain.Platform;

public readonly record struct SystemSettingsId(Guid Value)
{
    public static SystemSettingsId New() => new(Guid.CreateVersion7());
}
