using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Platform;

public sealed class SystemSettings : AggregateRoot<SystemSettingsId>
{
    private SystemSettings()
    {
    }

    public int RefreshMinSeconds { get; private set; }

    public int RefreshMaxSeconds { get; private set; }

    public int RetentionDays { get; private set; }

    public string IdleMessage { get; private set; } = string.Empty;

    public string TimeZone { get; private set; } = string.Empty;
}
