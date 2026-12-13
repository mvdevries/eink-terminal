using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Devices;

public sealed class QuickCycle : AggregateRoot<QuickCycleId>
{
    public const int MaxViews = 20;
    public const int DefaultTimeoutSeconds = 30;
    public const int MinTimeoutSeconds = 10;
    public const int MaxTimeoutSeconds = 600;

    private readonly List<QuickCycleView> _views = [];

    private QuickCycle()
    {
    }

    public DeviceId DeviceId { get; private set; }

    public bool Enabled { get; private set; }

    public int TimeoutSeconds { get; private set; } = DefaultTimeoutSeconds;

    public int Index { get; private set; }

    public DateTimeOffset? LastPressAt { get; private set; }

    public IReadOnlyList<QuickCycleView> Views => _views;

    public static QuickCycle Create(DeviceId deviceId) =>
        new() { Id = QuickCycleId.New(), DeviceId = deviceId };

    public static Result Validate(IReadOnlyList<ViewId> viewIds, int timeoutSeconds)
    {
        if (viewIds.Count > MaxViews)
        {
            return QuickCycleErrors.TooManyViews();
        }

        if (viewIds.Distinct().Count() != viewIds.Count)
        {
            return QuickCycleErrors.DuplicateViews();
        }

        return timeoutSeconds is < MinTimeoutSeconds or > MaxTimeoutSeconds
            ? QuickCycleErrors.TimeoutOutOfRange()
            : Result.Success();
    }

    public static bool IsWithinWindow(DateTimeOffset? lastPressAt, DateTimeOffset now, int timeoutSeconds)
    {
        if (lastPressAt is not { } last)
        {
            return false;
        }

        var elapsed = now - last;
        return elapsed >= TimeSpan.Zero && elapsed <= TimeSpan.FromSeconds(timeoutSeconds);
    }

    public static int NextIndex(int index, DateTimeOffset? lastPressAt, DateTimeOffset now, int timeoutSeconds, int count)
    {
        if (count <= 0)
        {
            return 0;
        }

        return IsWithinWindow(lastPressAt, now, timeoutSeconds) ? (index + 1) % count : 0;
    }

    public Result Configure(bool enabled, IReadOnlyList<ViewId> viewIds, int timeoutSeconds)
    {
        var validation = Validate(viewIds, timeoutSeconds);
        if (validation.IsFailure)
        {
            return validation;
        }

        Enabled = enabled;
        TimeoutSeconds = timeoutSeconds;
        ReplaceViews(viewIds);
        ResetPosition();
        return Result.Success();
    }

    public IReadOnlyList<ViewId> OrderedViewIds() =>
        _views.OrderBy(view => view.Order).Select(view => view.ViewId).ToList();

    public int IndexForPressAt(DateTimeOffset now, int availableCount) =>
        NextIndex(Index, LastPressAt, now, TimeoutSeconds, availableCount);

    public void RecordPress(int index, DateTimeOffset now)
    {
        Index = index;
        LastPressAt = now;
    }

    private void ReplaceViews(IReadOnlyList<ViewId> viewIds)
    {
        _views.Clear();
        for (var order = 0; order < viewIds.Count; order++)
        {
            _views.Add(QuickCycleView.Create(viewIds[order], order));
        }
    }

    private void ResetPosition()
    {
        Index = 0;
        LastPressAt = null;
    }
}
