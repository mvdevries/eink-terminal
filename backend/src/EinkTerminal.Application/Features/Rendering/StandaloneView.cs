using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record ResolvedView(
    ViewId ViewId,
    AppId AppId,
    string Slug,
    string Entry,
    Template Template,
    JsonDocument EffectiveSettings);

public sealed record StandaloneView(ResolvedView View, JsonDocument Data);

public interface IStandaloneViewSource
{
    Task<StandaloneView?> ResolveAsync(ViewId viewId, bool refreshData, CancellationToken cancellationToken);
}
