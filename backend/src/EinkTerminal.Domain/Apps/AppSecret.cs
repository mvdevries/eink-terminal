using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Apps;

public sealed class AppSecret : Entity<AppSecretId>
{
    private AppSecret()
    {
    }

    public string Key { get; private set; } = string.Empty;

    public string ProtectedValue { get; private set; } = string.Empty;
}
