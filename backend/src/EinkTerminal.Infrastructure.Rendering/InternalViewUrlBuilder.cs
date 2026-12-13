using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Options;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class InternalViewUrlBuilder(IOptions<EinkTerminalOptions> options) : IInternalViewUrlBuilder
{
    private readonly Uri _baseUri = new(options.Value.BaseUrl, UriKind.Absolute);

    public Uri ForSlide(SlideId slideId) =>
        new(_baseUri, $"/internal/render/slides/{slideId.Value}");

    public Uri ForSystemIdle(string message) =>
        new(_baseUri, $"/internal/render/system/idle?message={Uri.EscapeDataString(message)}");

    public Uri ForSystemPending() =>
        new(_baseUri, "/internal/render/system/pending");

    public Uri ForSystemError(string reason) =>
        new(_baseUri, $"/internal/render/system/error?reason={Uri.EscapeDataString(reason)}");

    public Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position) =>
        new(_baseUri, $"/internal/apps/{Uri.EscapeDataString(slug)}/{EscapePath(entry)}?slide={slideId.Value}&position={position}");

    public Uri ForView(ViewId viewId) =>
        new(_baseUri, $"/internal/render/views/{viewId.Value}");

    public Uri ForStandaloneAppView(string slug, string entry, ViewId viewId) =>
        new(_baseUri, $"/internal/apps/{Uri.EscapeDataString(slug)}/{EscapePath(entry)}?view={viewId.Value}");

    private static string EscapePath(string entry) =>
        string.Join('/', entry.Split('/').Select(Uri.EscapeDataString));
}
