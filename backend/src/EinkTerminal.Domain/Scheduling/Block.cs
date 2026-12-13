using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class Block : Entity<BlockId>
{
    private const double SecondsPerDay = 24 * 60 * 60;

    private readonly List<Slide> _slides = [];

    private Block()
    {
    }

    public TimeOnly Start { get; private set; }

    public TimeOnly End { get; private set; }

    public int IntervalSeconds { get; private set; }

    public int Order { get; private set; }

    public Rotation Rotation { get; private set; }

    public IReadOnlyList<Slide> Slides => _slides;

    internal static Result<Block> Create(TimeOnly start, TimeOnly end, int intervalSeconds, int order, Rotation rotation)
    {
        var validation = ValidateWindow(start, end, intervalSeconds);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        return new Block
        {
            Id = BlockId.New(),
            Start = start,
            End = end,
            IntervalSeconds = intervalSeconds,
            Order = order,
            Rotation = rotation,
        };
    }

    internal Result Apply(TimeOnly start, TimeOnly end, int intervalSeconds, Rotation rotation)
    {
        var validation = ValidateWindow(start, end, intervalSeconds);
        if (validation.IsFailure)
        {
            return validation;
        }

        Start = start;
        End = end;
        IntervalSeconds = intervalSeconds;
        Rotation = rotation;
        return Result.Success();
    }

    internal void SetOrder(int order) => Order = order;

    internal Result<Slide> AddSlide(Layout layout, IReadOnlyList<SlideViewDefinition> views)
    {
        var slide = Slide.Create(_slides.Count, layout, views);
        if (slide.IsFailure)
        {
            return slide.Error;
        }

        _slides.Add(slide.Value);
        return slide;
    }

    internal Result UpdateSlide(SlideId slideId, Layout layout, IReadOnlyList<SlideViewDefinition> views)
    {
        var slide = _slides.SingleOrDefault(value => value.Id == slideId);
        if (slide is null)
        {
            return SchedulingErrors.SlideNotFound();
        }

        return slide.Apply(layout, views);
    }

    internal Result RemoveSlide(SlideId slideId)
    {
        var slide = _slides.SingleOrDefault(value => value.Id == slideId);
        if (slide is null)
        {
            return SchedulingErrors.SlideNotFound();
        }

        _slides.Remove(slide);
        Renumber();
        return Result.Success();
    }

    internal Result ReorderSlides(IReadOnlyList<SlideId> order)
    {
        if (order.Count != _slides.Count || order.Distinct().Count() != _slides.Count
            || order.Any(id => _slides.All(slide => slide.Id != id)))
        {
            return SchedulingErrors.IncompleteSlideOrder();
        }

        var position = 0;
        foreach (var id in order)
        {
            _slides.Single(slide => slide.Id == id).SetOrder(position);
            position++;
        }

        _slides.Sort((left, right) => left.Order.CompareTo(right.Order));
        return Result.Success();
    }

    internal double StartSeconds => SecondsOf(Start);

    internal double EndSeconds => SecondsOfEnd(End);

    internal bool Covers(TimeOnly time)
    {
        var seconds = SecondsOf(time);
        return StartSeconds <= seconds && seconds < EndSeconds;
    }

    internal bool Overlaps(TimeOnly start, TimeOnly end) =>
        StartSeconds < SecondsOfEnd(end) && SecondsOf(start) < EndSeconds;

    private static double SecondsOf(TimeOnly time) => time.ToTimeSpan().TotalSeconds;

    private static double SecondsOfEnd(TimeOnly end) => end == TimeOnly.MinValue ? SecondsPerDay : SecondsOf(end);

    private void Renumber()
    {
        var position = 0;
        foreach (var slide in _slides.OrderBy(slide => slide.Order).ToList())
        {
            slide.SetOrder(position);
            position++;
        }

        _slides.Sort((left, right) => left.Order.CompareTo(right.Order));
    }

    private static Result ValidateWindow(TimeOnly start, TimeOnly end, int intervalSeconds)
    {
        if (SecondsOfEnd(end) <= SecondsOf(start))
        {
            return SchedulingErrors.InvalidTimeRange();
        }

        if (intervalSeconds <= 0)
        {
            return SchedulingErrors.InvalidInterval();
        }

        return Result.Success();
    }
}
