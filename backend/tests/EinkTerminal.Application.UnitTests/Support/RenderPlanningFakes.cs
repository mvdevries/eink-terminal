using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Support;

public sealed class FakeInternalViewUrlBuilder : IInternalViewUrlBuilder
{
    private static readonly Uri BaseUri = new("http://localhost/", UriKind.Absolute);

    public Uri ForSlide(SlideId slideId) =>
        new(BaseUri, $"internal/render/slides/{slideId.Value}");

    public Uri ForSystemPending(string language) =>
        new(BaseUri, "internal/render/system/pending");

    public Uri ForSystemError(string reason, string language) =>
        new(BaseUri, $"internal/render/system/error?reason={Uri.EscapeDataString(reason)}");

    public Uri ForSystemSleeping(SleepingScreen screen, string language) =>
        new(BaseUri, $"internal/render/system/sleeping?from={screen.From:HH\\:mm}&until={screen.Until:HH\\:mm}&now={screen.Now:HH\\:mm}&night={screen.Night}&next={Uri.EscapeDataString(screen.NextSlideName ?? string.Empty)}");

    public Uri ForSystemNothingScheduled(int appCount, string language) =>
        new(BaseUri, $"internal/render/system/nothing-scheduled?apps={appCount}");

    public Uri ForStateView(ViewId viewId, DeviceScreenState state) =>
        new(BaseUri, $"internal/render/views/{viewId.Value}?state={Uri.EscapeDataString(state.ToJson())}");

    public Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position) =>
        new(BaseUri, $"internal/apps/{slug}/{entry}?slide={slideId.Value}&position={position}");

    public Uri ForView(ViewId viewId) =>
        new(BaseUri, $"internal/render/views/{viewId.Value}");

    public Uri ForStandaloneAppView(string slug, string entry, ViewId viewId, DeviceScreenState? state = null) =>
        new(BaseUri, state is null
            ? $"internal/apps/{slug}/{entry}?view={viewId.Value}"
            : $"internal/apps/{slug}/{entry}?view={viewId.Value}&state={Uri.EscapeDataString(state.ToJson())}");
}

public static class SlidePlan
{
    public static DayPlan WithSlides(int slideCount)
    {
        var plan = DayPlan.Create(ScheduleId.New(), "Sample plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence).Value;
        for (var index = 0; index < slideCount; index++)
        {
            plan.AddSlide(block.Id, Layout.Full, [new SlideViewDefinition(ViewPosition.Full, Domain.Apps.ViewId.New(), null)]);
        }

        return plan;
    }

    public static Slide Slide(DayPlan plan, int index) => plan.Blocks[0].Slides[index];

    public static BlockId BlockId(DayPlan plan) => plan.Blocks[0].Id;
}
