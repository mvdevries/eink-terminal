using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Support;

public sealed class FakeInternalViewUrlBuilder : IInternalViewUrlBuilder
{
    private static readonly Uri BaseUri = new("http://localhost/", UriKind.Absolute);

    public Uri ForSlide(SlideId slideId) =>
        new(BaseUri, $"internal/render/slides/{slideId.Value}");

    public Uri ForSystemIdle(string message) =>
        new(BaseUri, $"internal/render/system/idle?message={Uri.EscapeDataString(message)}");

    public Uri ForSystemPending() =>
        new(BaseUri, "internal/render/system/pending");

    public Uri ForSystemError(string reason) =>
        new(BaseUri, $"internal/render/system/error?reason={Uri.EscapeDataString(reason)}");

    public Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position) =>
        new(BaseUri, $"internal/apps/{slug}/{entry}?slide={slideId.Value}&position={position}");

    public Uri ForView(ViewId viewId) =>
        new(BaseUri, $"internal/render/views/{viewId.Value}");

    public Uri ForStandaloneAppView(string slug, string entry, ViewId viewId) =>
        new(BaseUri, $"internal/apps/{slug}/{entry}?view={viewId.Value}");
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
