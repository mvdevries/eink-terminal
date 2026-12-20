using System.Globalization;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Options;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class InternalViewUrlBuilder(IOptions<EinkTerminalOptions> options) : IInternalViewUrlBuilder
{
    private const string TimeFormat = "HH:mm";

    private readonly Uri _baseUri = new(options.Value.BaseUrl, UriKind.Absolute);

    public Uri ForSlide(SlideId slideId) =>
        new(_baseUri, $"/internal/render/slides/{slideId.Value}");

    public Uri ForSystemPending(string language) =>
        new(_baseUri, $"/internal/render/system/pending?{LanguageQuery(language)}");

    public Uri ForSystemError(string reason, string language) =>
        new(_baseUri, $"/internal/render/system/error?reason={Uri.EscapeDataString(reason)}&{LanguageQuery(language)}");

    public Uri ForSystemSleeping(SleepingScreen screen, string language) =>
        new(_baseUri, $"/internal/render/system/sleeping?{SleepingQuery(screen)}&{LanguageQuery(language)}");

    public Uri ForSystemNothingScheduled(int appCount, string language) =>
        new(_baseUri, $"/internal/render/system/nothing-scheduled?apps={appCount.ToString(CultureInfo.InvariantCulture)}&{LanguageQuery(language)}");

    public Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position) =>
        new(_baseUri, $"/internal/apps/{Uri.EscapeDataString(slug)}/{EscapePath(entry)}?slide={slideId.Value}&position={position}");

    public Uri ForView(ViewId viewId) =>
        new(_baseUri, $"/internal/render/views/{viewId.Value}");

    public Uri ForStateView(ViewId viewId, DeviceScreenState state) =>
        new(_baseUri, $"/internal/render/views/{viewId.Value}?state={Uri.EscapeDataString(state.ToJson())}");

    public Uri ForStandaloneAppView(string slug, string entry, ViewId viewId, DeviceScreenState? state = null) =>
        new(_baseUri, $"/internal/apps/{Uri.EscapeDataString(slug)}/{EscapePath(entry)}?view={viewId.Value}{StateQuery(state)}");

    private static string SleepingQuery(SleepingScreen screen)
    {
        var query = $"from={FormatTime(screen.From)}&until={FormatTime(screen.Until)}&now={FormatTime(screen.Now)}&night={(screen.Night ? "true" : "false")}";
        return screen.NextSlideName is { } next ? $"{query}&next={Uri.EscapeDataString(next)}" : query;
    }

    private static string LanguageQuery(string language) =>
        $"lang={Uri.EscapeDataString(language)}";

    private static string StateQuery(DeviceScreenState? state) =>
        state is null ? string.Empty : $"&state={Uri.EscapeDataString(state.ToJson())}";

    private static string FormatTime(TimeOnly time) =>
        time.ToString(TimeFormat, CultureInfo.InvariantCulture);

    private static string EscapePath(string entry) =>
        string.Join('/', entry.Split('/').Select(Uri.EscapeDataString));
}
