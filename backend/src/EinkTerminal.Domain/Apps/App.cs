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
}
