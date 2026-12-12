using System.Text.Json;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Apps;

public sealed class AppDataCache : AggregateRoot<AppDataCacheId>
{
    private AppDataCache()
    {
    }

    public AppId AppId { get; private set; }

    public string SettingsHash { get; private set; } = string.Empty;

    public JsonDocument Data { get; private set; } = null!;

    public DateTimeOffset FetchedAt { get; private set; }
}
