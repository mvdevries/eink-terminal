namespace EinkTerminal.Domain.Scheduling;

public static class Scheduler
{
    private const double SecondsPerDay = 86_400d;

    public static ScheduleResolution Resolve(
        Schedule schedule,
        IReadOnlyDictionary<DayPlanId, DayPlan> dayPlans,
        DateTimeOffset now,
        SchedulerSettings settings,
        IReadOnlySet<SlideId>? skippedSlides = null)
    {
        var weekday = now.DayOfWeek;
        var time = TimeOnly.FromTimeSpan(now.TimeOfDay);
        var nowSeconds = now.TimeOfDay.TotalSeconds;

        var covering = CoveringBlock(PlansFor(schedule, dayPlans, weekday), time);

        if (covering is not null)
        {
            var slides = covering.Slides
                .Where(slide => skippedSlides is null || !skippedSlides.Contains(slide.Id))
                .OrderBy(slide => slide.Order)
                .ToList();
            if (slides.Count > 0)
            {
                return ResolveActiveSlide(covering, slides, now, nowSeconds, settings);
            }

            var untilBlockEnd = covering.EndSeconds - nowSeconds;
            return ResolveWithoutSlide(schedule, dayPlans, now, settings.Clamp(untilBlockEnd), skippedSlides);
        }

        var untilNext = SecondsUntilNextBlock(schedule, dayPlans, weekday, nowSeconds, _ => true);
        var refresh = untilNext is null ? settings.MaxRefreshSeconds : settings.Clamp(untilNext.Value.Seconds);
        return ResolveWithoutSlide(schedule, dayPlans, now, refresh, skippedSlides);
    }

    private static ScheduleResolution ResolveWithoutSlide(
        Schedule schedule,
        IReadOnlyDictionary<DayPlanId, DayPlan> dayPlans,
        DateTimeOffset now,
        int refreshRateSeconds,
        IReadOnlySet<SlideId>? skippedSlides)
    {
        var nowSeconds = now.TimeOfDay.TotalSeconds;
        var next = SecondsUntilNextBlock(schedule, dayPlans, now.DayOfWeek, nowSeconds, HasSlides);
        if (next is null)
        {
            return ScheduleResolution.NothingScheduled(refreshRateSeconds);
        }

        var sleepFrom = SleepStart(schedule, dayPlans, now, nowSeconds);
        var sleepUntil = StartOfDay(now).AddDays(next.Value.DayOffset).Add(next.Value.Block.Start.ToTimeSpan());
        return ScheduleResolution.Sleeping(refreshRateSeconds, sleepFrom, sleepUntil, FirstSlide(next.Value.Block, skippedSlides));
    }

    private static bool HasSlides(Block block) => block.Slides.Count > 0;

    private static Slide FirstSlide(Block block, IReadOnlySet<SlideId>? skippedSlides)
    {
        var ordered = block.Slides.OrderBy(slide => slide.Order).ToList();
        return ordered.FirstOrDefault(slide => skippedSlides is null || !skippedSlides.Contains(slide.Id)) ?? ordered[0];
    }

    private static DateTimeOffset SleepStart(
        Schedule schedule,
        IReadOnlyDictionary<DayPlanId, DayPlan> dayPlans,
        DateTimeOffset now,
        double nowSeconds)
    {
        var lastEnd = PlansFor(schedule, dayPlans, now.DayOfWeek)
            .SelectMany(plan => plan.Blocks)
            .Where(block => HasSlides(block) && block.EndSeconds <= nowSeconds)
            .OrderByDescending(block => block.EndSeconds)
            .Select(block => (TimeOnly?)block.End)
            .FirstOrDefault();

        var startOfDay = StartOfDay(now);
        return lastEnd is { } end ? startOfDay.Add(end.ToTimeSpan()) : startOfDay;
    }

    private static ScheduleResolution ResolveActiveSlide(
        Block block,
        IReadOnlyList<Slide> slides,
        DateTimeOffset now,
        double nowSeconds,
        SchedulerSettings settings)
    {
        var elapsed = nowSeconds - SecondsOf(block.Start);
        var interval = block.IntervalSeconds;
        var count = slides.Count;

        var index = (int)Math.Floor(elapsed / interval);
        var position = ((index % count) + count) % count;

        var active = block.Rotation == Rotation.Shuffle
            ? slides[ShufflePermutation(count, Seed(now, block.Id))[position]]
            : slides[position];

        var untilBlockEnd = block.EndSeconds - nowSeconds;
        double untilChange;
        if (count > 1)
        {
            var untilSlideBoundary = interval - (elapsed - (index * (double)interval));
            untilChange = Math.Min(untilSlideBoundary, untilBlockEnd);
        }
        else
        {
            untilChange = untilBlockEnd;
        }

        return ScheduleResolution.OnSlide(block.Id, active, settings.Clamp(untilChange));
    }

    private static DateTimeOffset StartOfDay(DateTimeOffset now) => new(now.Date, now.Offset);

    private static IReadOnlyList<DayPlan> PlansFor(Schedule schedule, IReadOnlyDictionary<DayPlanId, DayPlan> dayPlans, DayOfWeek weekday) =>
        schedule.DayPlansFor(weekday)
            .Select(dayPlanId => dayPlans.GetValueOrDefault(dayPlanId))
            .OfType<DayPlan>()
            .ToList();

    private static Block? CoveringBlock(IReadOnlyList<DayPlan> plans, TimeOnly time) =>
        plans.SelectMany(plan => plan.Blocks)
            .Where(block => block.Covers(time))
            .OrderBy(block => block.Start)
            .FirstOrDefault();

    private static (Block Block, double Seconds, int DayOffset)? SecondsUntilNextBlock(
        Schedule schedule,
        IReadOnlyDictionary<DayPlanId, DayPlan> dayPlans,
        DayOfWeek weekday,
        double nowSeconds,
        Func<Block, bool> include)
    {
        (Block Block, double Seconds, int DayOffset)? best = null;
        for (var offset = 0; offset <= 7; offset++)
        {
            var day = (DayOfWeek)(((int)weekday + offset) % 7);
            foreach (var block in PlansFor(schedule, dayPlans, day).SelectMany(plan => plan.Blocks).Where(include))
            {
                var delta = (offset * SecondsPerDay) + SecondsOf(block.Start) - nowSeconds;
                if (delta <= 0)
                {
                    continue;
                }

                if (best is null || delta < best.Value.Seconds)
                {
                    best = (block, delta, offset);
                }
            }
        }

        return best;
    }

    private static double SecondsOf(TimeOnly time) => time.ToTimeSpan().TotalSeconds;

    private static ulong Seed(DateTimeOffset now, BlockId blockId)
    {
        var date = now.Date;
        var seed = (ulong)((date.Year * 10_000) + (date.Month * 100) + date.Day);
        foreach (var value in blockId.Value.ToByteArray())
        {
            seed = (seed * 131) + value;
        }

        return seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
    }

    private static int[] ShufflePermutation(int count, ulong seed)
    {
        var indices = new int[count];
        for (var i = 0; i < count; i++)
        {
            indices[i] = i;
        }

        var state = seed;
        for (var i = count - 1; i > 0; i--)
        {
            state = NextRandom(state);
            var j = (int)(state % (ulong)(i + 1));
            (indices[i], indices[j]) = (indices[j], indices[i]);
        }

        return indices;
    }

    private static ulong NextRandom(ulong state)
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }
}
