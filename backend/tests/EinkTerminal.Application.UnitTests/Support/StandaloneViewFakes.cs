using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.UnitTests.Support;

public sealed class StubStandaloneViewSource : IStandaloneViewSource
{
    private readonly Dictionary<ViewId, StandaloneView> _views = [];

    public List<(ViewId ViewId, bool RefreshData)> Calls { get; } = [];

    public void Add(StandaloneView view) => _views[view.View.ViewId] = view;

    public Task<StandaloneView?> ResolveAsync(ViewId viewId, bool refreshData, CancellationToken cancellationToken)
    {
        Calls.Add((viewId, refreshData));
        return Task.FromResult(_views.GetValueOrDefault(viewId));
    }
}

public static class StandaloneViews
{
    public static StandaloneView Full(string slug = "weather", string data = "{\"temperature\":12}") =>
        Create(Template.Full, slug, data);

    public static StandaloneView Half(string slug = "agenda", string data = "{}") =>
        Create(Template.Half, slug, data);

    public static StandaloneView Create(Template template, string slug, string data, string settings = "{\"units\":\"metric\"}") =>
        new(
            new ResolvedView(ViewId.New(), AppId.New(), slug, "view/index.html", template, JsonDocument.Parse(settings)),
            JsonDocument.Parse(data));
}
