using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Apps;

public sealed class AppSecret : Entity<AppSecretId>
{
    private AppSecret()
    {
    }

    public string Key { get; private set; } = string.Empty;

    public string ProtectedValue { get; private set; } = string.Empty;

    public static AppSecret Create(string key, string protectedValue)
    {
        return new AppSecret
        {
            Id = AppSecretId.New(),
            Key = key,
            ProtectedValue = protectedValue,
        };
    }

    public void UpdateValue(string protectedValue) => ProtectedValue = protectedValue;
}
