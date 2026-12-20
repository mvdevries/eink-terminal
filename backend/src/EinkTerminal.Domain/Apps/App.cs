using System.Text.Json;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Apps;

public sealed class App : AggregateRoot<AppId>
{
    private readonly List<View> _views = [];
    private readonly List<AppSecret> _secrets = [];

    private App()
    {
    }

    public string Slug { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Path { get; private set; } = string.Empty;

    public JsonDocument Manifest { get; private set; } = null!;

    public string Version { get; private set; } = string.Empty;

    public AppStatus Status { get; private set; }

    public string? LastError { get; private set; }

    public JsonDocument? Settings { get; private set; }

    public AppSource Source { get; private set; } = null!;

    public IReadOnlyList<View> Views => _views;

    public IReadOnlyList<AppSecret> Secrets => _secrets;

    public static App CreateOk(string slug, string name, string version, string path, JsonDocument manifest, AppSource source)
    {
        var app = CreateBase(slug, path, manifest, source);
        app.Name = name;
        app.Version = version;
        app.Status = AppStatus.Ok;
        return app;
    }

    public static App CreateBroken(string slug, string path, JsonDocument manifest, AppSource source, string error)
    {
        var app = CreateBase(slug, path, manifest, source);
        app.Name = slug;
        app.Status = AppStatus.Broken;
        app.LastError = error;
        return app;
    }

    public void MarkOk(string name, string version, JsonDocument manifest)
    {
        Name = name;
        Version = version;
        Manifest = manifest;
        Status = AppStatus.Ok;
        LastError = null;
    }

    public void MarkBroken(JsonDocument manifest, string error)
    {
        Manifest = manifest;
        Status = AppStatus.Broken;
        LastError = error;
    }

    public void ReplaceViews(IEnumerable<View> views)
    {
        _views.Clear();
        _views.AddRange(views);
    }

    public void SyncViews(IReadOnlyList<View> definitions)
    {
        var keys = definitions.Select(definition => definition.Key).ToHashSet(StringComparer.Ordinal);
        _views.RemoveAll(view => !keys.Contains(view.Key));

        foreach (var definition in definitions)
        {
            var existing = _views.Find(view => view.Key == definition.Key);
            if (existing is null)
            {
                _views.Add(definition);
            }
            else
            {
                existing.UpdateFrom(definition);
            }
        }
    }

    public void ApplyDisplayNames(string name, IReadOnlyDictionary<string, string> viewNames)
    {
        if (Status != AppStatus.Ok)
        {
            return;
        }

        Name = name;
        foreach (var view in _views)
        {
            if (viewNames.TryGetValue(view.Key, out var viewName))
            {
                view.Rename(viewName);
            }
        }
    }

    public void SetSettings(JsonDocument? settings) => Settings = settings;

    public void SetSecret(string key, string protectedValue)
    {
        var existing = _secrets.Find(secret => secret.Key == key);

        if (existing is null)
        {
            _secrets.Add(AppSecret.Create(key, protectedValue));
        }
        else
        {
            existing.UpdateValue(protectedValue);
        }
    }

    public void RemoveSecret(string key)
    {
        var existing = _secrets.Find(secret => secret.Key == key);

        if (existing is not null)
        {
            _secrets.Remove(existing);
        }
    }

    public void PruneSecrets(IReadOnlyCollection<string> keptKeys)
    {
        _secrets.RemoveAll(secret => !keptKeys.Contains(secret.Key));
    }

    private static App CreateBase(string slug, string path, JsonDocument manifest, AppSource source)
    {
        return new App
        {
            Id = AppId.New(),
            Slug = slug,
            Path = path,
            Manifest = manifest,
            Source = source,
        };
    }
}
