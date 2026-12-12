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

    public static AppDataCache Create(AppId appId, string settingsHash, JsonDocument data, DateTimeOffset fetchedAt)
    {
        return new AppDataCache
        {
            Id = AppDataCacheId.New(),
            AppId = appId,
            SettingsHash = settingsHash,
            Data = data,
            FetchedAt = fetchedAt,
        };
    }

    public void Update(JsonDocument data, DateTimeOffset fetchedAt)
    {
        Data = data;
        FetchedAt = fetchedAt;
    }

    public bool IsFresh(DateTimeOffset now, int ttlSeconds) =>
        now - FetchedAt < TimeSpan.FromSeconds(ttlSeconds);
}
