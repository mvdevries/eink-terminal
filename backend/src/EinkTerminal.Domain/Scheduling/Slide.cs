using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class Slide : Entity<SlideId>
{
    private readonly List<SlideView> _views = [];

    private Slide()
    {
    }

    public int Order { get; private set; }

    public Layout Layout { get; private set; }

    public IReadOnlyList<SlideView> Views => _views;

    internal static Result<Slide> Create(int order, Layout layout, IReadOnlyList<SlideViewDefinition> views)
    {
        var validation = ValidateViews(layout, views);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var slide = new Slide { Id = SlideId.New(), Order = order, Layout = layout };
        slide.ReplaceViews(views);
        return slide;
    }

    internal Result Apply(Layout layout, IReadOnlyList<SlideViewDefinition> views)
    {
        var validation = ValidateViews(layout, views);
        if (validation.IsFailure)
        {
            return validation;
        }

        Layout = layout;
        ReplaceViews(views);
        return Result.Success();
    }

    internal void SetOrder(int order) => Order = order;

    private void ReplaceViews(IReadOnlyList<SlideViewDefinition> views)
    {
        _views.Clear();
        foreach (var definition in views)
        {
            _views.Add(SlideView.Create(definition));
        }
    }

    private static Result ValidateViews(Layout layout, IReadOnlyList<SlideViewDefinition> views) => layout switch
    {
        Layout.Full => IsFull(views) ? Result.Success() : SchedulingErrors.InvalidFullLayout(),
        Layout.Split => IsSplit(views) ? Result.Success() : SchedulingErrors.InvalidSplitLayout(),
        _ => SchedulingErrors.InvalidFullLayout(),
    };

    private static bool IsFull(IReadOnlyList<SlideViewDefinition> views) =>
        views.Count == 1 && views[0].Position == ViewPosition.Full;

    private static bool IsSplit(IReadOnlyList<SlideViewDefinition> views) =>
        views.Count == 2
        && views.Any(view => view.Position == ViewPosition.Left)
        && views.Any(view => view.Position == ViewPosition.Right);
}
