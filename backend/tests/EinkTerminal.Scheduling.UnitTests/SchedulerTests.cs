using EinkTerminal.Domain.Scheduling;
using static EinkTerminal.Scheduling.UnitTests.SchedulingTestData;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class SchedulerTests
{
    private static readonly SchedulerSettings Settings = SchedulerSettings.Default;

    [Test]
    [DisplayName("given the block start when resolving then the first sequence slide is active")]
    public async Task GivenTheBlockStartWhenResolvingThenTheFirstSequenceSlideIsActive()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Slide);
        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[0].Id);
        await Assert.That(resolution.BlockId).IsEqualTo(plan.Blocks[0].Id);
    }

    [Test]
    [DisplayName("given a block until midnight when resolving in the last minute then its slide is active")]
    public async Task GivenABlockUntilMidnightWhenResolvingInTheLastMinuteThenItsSlideIsActive()
    {
        var plan = PlanWithSlides(new TimeOnly(18, 0), TimeOnly.MinValue, 3600, Rotation.Sequence, 1);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 23, 59, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Slide);
        await Assert.That(resolution.BlockId).IsEqualTo(plan.Blocks[0].Id);
    }

    [Test]
    [DisplayName("given a block until midnight when resolving then refresh counts down to midnight")]
    public async Task GivenABlockUntilMidnightWhenResolvingThenRefreshCountsDownToMidnight()
    {
        var plan = PlanWithSlides(new TimeOnly(18, 0), TimeOnly.MinValue, 86400, Rotation.Sequence, 1);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 23, 0), Settings);

        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.Clamp(3600));
    }

    [Test]
    [DisplayName("given time inside the second interval when resolving then the second sequence slide is active")]
    public async Task GivenTimeInsideTheSecondIntervalWhenResolvingThenTheSecondSequenceSlideIsActive()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[1].Id);
    }

    [Test]
    [DisplayName("given time past a full rotation when resolving then the rotation wraps to the first slide")]
    public async Task GivenTimePastAFullRotationWhenResolvingThenTheRotationWrapsToTheFirstSlide()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), Settings);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[0].Id);
    }

    [Test]
    [DisplayName("given time mid interval when resolving then refresh counts down to the next slide")]
    public async Task GivenTimeMidIntervalWhenResolvingThenRefreshCountsDownToTheNextSlide()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 30), Settings);

        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    [DisplayName("given a short interval when resolving then refresh is clamped to the minimum")]
    public async Task GivenAShortIntervalWhenResolvingThenRefreshIsClampedToTheMinimum()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 10, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9), Settings);

        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MinRefreshSeconds);
    }

    [Test]
    [DisplayName("given a single slide block when resolving then refresh runs until the block ends")]
    public async Task GivenASingleSlideBlockWhenResolvingThenRefreshRunsUntilTheBlockEnds()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 1);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 10), Settings);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[0].Id);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(3000);
    }

    [Test]
    [DisplayName("given a gap before the first block when resolving then it sleeps from the beginning of the day until the block starts")]
    public async Task GivenAGapBeforeTheFirstBlockWhenResolvingThenItSleepsFromTheBeginningOfTheDayUntilTheBlockStarts()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 8, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.Slide).IsNull();
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
        await Assert.That(resolution.SleepFrom).IsEqualTo(On(DayOfWeek.Monday, 0));
        await Assert.That(resolution.SleepUntil).IsEqualTo(On(DayOfWeek.Monday, 9));
        await Assert.That(resolution.NextSlide!.Id).IsEqualTo(plan.Blocks[0].Slides[0].Id);
    }

    [Test]
    [DisplayName("given a gap after an empty block when resolving then it sleeps until the next filled block")]
    public async Task GivenAGapAfterAnEmptyBlockWhenResolvingThenItSleepsUntilTheNextFilledBlock()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Two blocks").Value;
        plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence);
        var second = plan.AddBlock(new TimeOnly(11, 0), new TimeOnly(12, 0), 300, Rotation.Sequence).Value;
        plan.AddSlide(second.Id, Layout.Full, [FullView()]);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    [DisplayName("given only an empty block covering now when resolving then nothing is scheduled until the block ends")]
    public async Task GivenOnlyAnEmptyBlockCoveringNowWhenResolvingThenNothingIsScheduledUntilTheBlockEnds()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 3600, Rotation.Sequence, 0);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.NothingScheduled);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    [DisplayName("given no day plan for today when resolving then it sleeps at the maximum refresh")]
    public async Task GivenNoDayPlanForTodayWhenResolvingThenItSleepsAtTheMaximumRefresh()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Tuesday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MaxRefreshSeconds);
    }

    [Test]
    [DisplayName("given an empty schedule when resolving then nothing is scheduled at the maximum refresh without a sleep window")]
    public async Task GivenAnEmptyScheduleWhenResolvingThenNothingIsScheduledAtTheMaximumRefreshWithoutASleepWindow()
    {
        var (schedule, plans) = Week([]);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.NothingScheduled);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MaxRefreshSeconds);
        await Assert.That(resolution.SleepFrom).IsNull();
        await Assert.That(resolution.SleepUntil).IsNull();
        await Assert.That(resolution.Slide).IsNull();
    }

    [Test]
    [DisplayName("given the same moment when resolving a shuffle block twice then the active slide is identical")]
    public async Task GivenTheSameMomentWhenResolvingAShuffleBlockTwiceThenTheActiveSlideIsIdentical()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Shuffle, 4);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var first = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 11), Settings);
        var second = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 11), Settings);

        await Assert.That(first.Slide!.Id).IsEqualTo(second.Slide!.Id);
    }

    [Test]
    [DisplayName("given the same interval when resolving a shuffle block then the slide is stable within the interval")]
    public async Task GivenTheSameIntervalWhenResolvingAShuffleBlockThenTheSlideIsStableWithinTheInterval()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Shuffle, 4);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var early = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 5), Settings);
        var late = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 55), Settings);

        await Assert.That(early.Slide!.Id).IsEqualTo(late.Slide!.Id);
    }

    [Test]
    [DisplayName("given a full shuffle rotation when resolving then every slide appears exactly once")]
    public async Task GivenAFullShuffleRotationWhenResolvingThenEverySlideAppearsExactlyOnce()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Shuffle, 4);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var seen = Enumerable.Range(0, 4)
            .Select(hour => Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9 + hour), Settings).Slide!.Id)
            .ToList();

        await Assert.That(seen.Distinct().Count()).IsEqualTo(4);
    }

    [Test]
    [DisplayName("given only a later weekday has a plan when resolving then the sleep refresh reaches the next day capped")]
    public async Task GivenOnlyALaterWeekdayHasAPlanWhenResolvingThenTheSleepRefreshReachesTheNextDayCapped()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Tuesday, plan);
        var generous = new SchedulerSettings(60, 172_800);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9), generous);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(86_400);
    }

    [Test]
    [DisplayName("given today is fully past when resolving then the next block wraps to next week")]
    public async Task GivenTodayIsFullyPastWhenResolvingThenTheNextBlockWrapsToNextWeek()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var generous = new SchedulerSettings(60, 1_000_000);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), generous);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo((7 * 86_400) - (3 * 3600));
    }

    [Test]
    [DisplayName("given two plans on one day when resolving in each window then each plan supplies its block")]
    public async Task GivenTwoPlansOnOneDayWhenResolvingInEachWindowThenEachPlanSuppliesItsBlock()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 1, "Morning");
        var evening = PlanWithSlides(new TimeOnly(18, 0), new TimeOnly(22, 0), 3600, Rotation.Sequence, 1, "Evening");
        var (schedule, plans) = Week([(DayOfWeek.Monday, morning), (DayOfWeek.Monday, evening)]);

        var atMorning = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9), Settings);
        var atEvening = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 19), Settings);

        await Assert.That(atMorning.BlockId).IsEqualTo(morning.Blocks[0].Id);
        await Assert.That(atEvening.BlockId).IsEqualTo(evening.Blocks[0].Id);
    }

    [Test]
    [DisplayName("given two plans on one day when between them then the refresh counts down to the second plan")]
    public async Task GivenTwoPlansOnOneDayWhenBetweenThemThenTheRefreshCountsDownToTheSecondPlan()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 1, "Morning");
        var evening = PlanWithSlides(new TimeOnly(18, 0), new TimeOnly(22, 0), 3600, Rotation.Sequence, 1, "Evening");
        var (schedule, plans) = Week([(DayOfWeek.Monday, morning), (DayOfWeek.Monday, evening)]);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 17, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.Clamp(1800));
    }

    [Test]
    [DisplayName("given a skipped slide when resolving then the rotation uses the remaining slides")]
    public async Task GivenASkippedSlideWhenResolvingThenTheRotationUsesTheRemainingSlides()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;
        var skipped = new HashSet<SlideId> { slides[1].Id };

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings, skipped);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[2].Id);
    }

    [Test]
    [DisplayName("given every slide skipped when resolving then the device sleeps")]
    public async Task GivenEverySlideSkippedWhenResolvingThenTheDeviceSleeps()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var skipped = plan.Blocks[0].Slides.Select(slide => slide.Id).ToHashSet();

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10), Settings, skipped);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
    }

    [Test]
    [DisplayName("given a gap between two filled blocks when resolving then it sleeps from the previous end until the next start")]
    public async Task GivenAGapBetweenTwoFilledBlocksWhenResolvingThenItSleepsFromThePreviousEndUntilTheNextStart()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Two filled blocks").Value;
        var first = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        plan.AddSlide(first.Id, Layout.Full, [FullView()]);
        var second = plan.AddBlock(new TimeOnly(11, 0), new TimeOnly(12, 0), 300, Rotation.Sequence).Value;
        var nextSlide = plan.AddSlide(second.Id, Layout.Full, [FullView()]).Value;
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.SleepFrom).IsEqualTo(On(DayOfWeek.Monday, 10));
        await Assert.That(resolution.SleepUntil).IsEqualTo(On(DayOfWeek.Monday, 11));
        await Assert.That(resolution.NextSlide!.Id).IsEqualTo(nextSlide.Id);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    [DisplayName("given a moment with fractions of a second when sleeping then the sleep times are exact block times")]
    public async Task GivenAMomentWithFractionsOfASecondWhenSleepingThenTheSleepTimesAreExactBlockTimes()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Evening").Value;
        var first = plan.AddBlock(new TimeOnly(21, 0), new TimeOnly(22, 15), 300, Rotation.Sequence).Value;
        plan.AddSlide(first.Id, Layout.Full, [FullView()]);
        var second = plan.AddBlock(new TimeOnly(23, 30), TimeOnly.MinValue, 300, Rotation.Sequence).Value;
        plan.AddSlide(second.Id, Layout.Full, [FullView()]);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var offset = TimeSpan.FromHours(1);
        var monday = new DateTimeOffset(On(DayOfWeek.Monday, 0).Date, offset);
        var now = monday.AddHours(22).AddMinutes(41).AddSeconds(17).AddTicks(1_234_567);

        var resolution = Scheduler.Resolve(schedule, plans, now, Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.SleepUntil!.Value.DateTime).IsEqualTo(monday.Date.AddHours(23).AddMinutes(30));
        await Assert.That(resolution.SleepUntil.Value.Offset).IsEqualTo(offset);
        await Assert.That(resolution.SleepFrom!.Value.DateTime).IsEqualTo(monday.Date.AddHours(22).AddMinutes(15));
    }

    [Test]
    [DisplayName("given the last block of today is over and a block tomorrow when resolving then it sleeps until tomorrow")]
    public async Task GivenTheLastBlockOfTodayIsOverAndABlockTomorrowWhenResolvingThenItSleepsUntilTomorrow()
    {
        var monday = PlanWithSlides(new TimeOnly(18, 0), new TimeOnly(22, 0), 3600, Rotation.Sequence, 1, "Evening");
        var tuesday = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(9, 0), 3600, Rotation.Sequence, 1, "Morning");
        var (schedule, plans) = Week([(DayOfWeek.Monday, monday), (DayOfWeek.Tuesday, tuesday)]);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 23), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.SleepFrom).IsEqualTo(On(DayOfWeek.Monday, 22));
        await Assert.That(resolution.SleepUntil).IsEqualTo(On(DayOfWeek.Tuesday, 7));
        await Assert.That(resolution.NextSlide!.Id).IsEqualTo(tuesday.Blocks[0].Slides[0].Id);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MaxRefreshSeconds);
    }

    [Test]
    [DisplayName("given a block until midnight when resolving just after midnight then it sleeps from midnight until the morning block")]
    public async Task GivenABlockUntilMidnightWhenResolvingJustAfterMidnightThenItSleepsFromMidnightUntilTheMorningBlock()
    {
        var monday = PlanWithSlides(new TimeOnly(18, 0), TimeOnly.MinValue, 3600, Rotation.Sequence, 1, "Evening");
        var tuesday = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(9, 0), 3600, Rotation.Sequence, 1, "Morning");
        var (schedule, plans) = Week([(DayOfWeek.Monday, monday), (DayOfWeek.Tuesday, tuesday)]);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Tuesday, 0, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.SleepFrom).IsEqualTo(On(DayOfWeek.Tuesday, 0));
        await Assert.That(resolution.SleepUntil).IsEqualTo(On(DayOfWeek.Tuesday, 7));
    }

    [Test]
    [DisplayName("given only empty blocks when resolving in a gap then nothing is scheduled")]
    public async Task GivenOnlyEmptyBlocksWhenResolvingInAGapThenNothingIsScheduled()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 0);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 8), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.NothingScheduled);
        await Assert.That(resolution.SleepUntil).IsNull();
        await Assert.That(resolution.NextSlide).IsNull();
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(3600);
    }

    [Test]
    [DisplayName("given a skipped first slide in the next block when sleeping then the next slide is the first remaining one")]
    public async Task GivenASkippedFirstSlideInTheNextBlockWhenSleepingThenTheNextSlideIsTheFirstRemainingOne()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;
        var skipped = new HashSet<SlideId> { slides[0].Id };

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 8), Settings, skipped);

        await Assert.That(resolution.NextSlide!.Id).IsEqualTo(slides[1].Id);
    }
}
