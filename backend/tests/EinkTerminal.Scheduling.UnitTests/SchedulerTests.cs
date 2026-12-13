using EinkTerminal.Domain.Scheduling;
using static EinkTerminal.Scheduling.UnitTests.SchedulingTestData;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class SchedulerTests
{
    private static readonly SchedulerSettings Settings = SchedulerSettings.Default;

    [Test]
    public async Task given_the_block_start_when_resolving_then_the_first_sequence_slide_is_active()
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
    public async Task given_a_block_until_midnight_when_resolving_in_the_last_minute_then_its_slide_is_active()
    {
        var plan = PlanWithSlides(new TimeOnly(18, 0), TimeOnly.MinValue, 3600, Rotation.Sequence, 1);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 23, 59, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Slide);
        await Assert.That(resolution.BlockId).IsEqualTo(plan.Blocks[0].Id);
    }

    [Test]
    public async Task given_a_block_until_midnight_when_resolving_then_refresh_counts_down_to_midnight()
    {
        var plan = PlanWithSlides(new TimeOnly(18, 0), TimeOnly.MinValue, 86400, Rotation.Sequence, 1);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 23, 0), Settings);

        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.Clamp(3600));
    }

    [Test]
    public async Task given_time_inside_the_second_interval_when_resolving_then_the_second_sequence_slide_is_active()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[1].Id);
    }

    [Test]
    public async Task given_time_past_a_full_rotation_when_resolving_then_the_rotation_wraps_to_the_first_slide()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), Settings);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[0].Id);
    }

    [Test]
    public async Task given_time_mid_interval_when_resolving_then_refresh_counts_down_to_the_next_slide()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 30), Settings);

        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    public async Task given_a_short_interval_when_resolving_then_refresh_is_clamped_to_the_minimum()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 10, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9), Settings);

        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MinRefreshSeconds);
    }

    [Test]
    public async Task given_a_single_slide_block_when_resolving_then_refresh_runs_until_the_block_ends()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 1);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 10), Settings);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[0].Id);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(3000);
    }

    [Test]
    public async Task given_a_gap_before_the_first_block_when_resolving_then_it_is_idle_until_the_block_starts()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 8, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.Slide).IsNull();
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    public async Task given_a_gap_between_two_blocks_when_resolving_then_it_is_idle_until_the_next_block()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Two blocks").Value;
        plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence);
        var second = plan.AddBlock(new TimeOnly(11, 0), new TimeOnly(12, 0), 300, Rotation.Sequence).Value;
        plan.AddSlide(second.Id, Layout.Full, [FullView()]);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    public async Task given_an_empty_block_covering_now_when_resolving_then_it_is_idle_until_the_block_ends()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 3600, Rotation.Sequence, 0);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(1800);
    }

    [Test]
    public async Task given_no_day_plan_for_today_when_resolving_then_it_is_idle_at_the_maximum_refresh()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Tuesday, plan);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MaxRefreshSeconds);
    }

    [Test]
    public async Task given_an_empty_schedule_when_resolving_then_it_is_idle_at_the_maximum_refresh()
    {
        var (schedule, plans) = Week([]);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.MaxRefreshSeconds);
    }

    [Test]
    public async Task given_the_same_moment_when_resolving_a_shuffle_block_twice_then_the_active_slide_is_identical()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Shuffle, 4);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var first = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 11), Settings);
        var second = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 11), Settings);

        await Assert.That(first.Slide!.Id).IsEqualTo(second.Slide!.Id);
    }

    [Test]
    public async Task given_the_same_interval_when_resolving_a_shuffle_block_then_the_slide_is_stable_within_the_interval()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Shuffle, 4);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var early = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 5), Settings);
        var late = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9, 55), Settings);

        await Assert.That(early.Slide!.Id).IsEqualTo(late.Slide!.Id);
    }

    [Test]
    public async Task given_a_full_shuffle_rotation_when_resolving_then_every_slide_appears_exactly_once()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Shuffle, 4);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);

        var seen = Enumerable.Range(0, 4)
            .Select(hour => Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9 + hour), Settings).Slide!.Id)
            .ToList();

        await Assert.That(seen.Distinct().Count()).IsEqualTo(4);
    }

    [Test]
    public async Task given_only_a_later_weekday_has_a_plan_when_resolving_then_idle_refresh_reaches_the_next_day_capped()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Tuesday, plan);
        var generous = new SchedulerSettings(60, 172_800);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 9), generous);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(86_400);
    }

    [Test]
    public async Task given_today_is_fully_past_when_resolving_then_the_next_block_wraps_to_next_week()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var generous = new SchedulerSettings(60, 1_000_000);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 12), generous);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo((7 * 86_400) - (3 * 3600));
    }

    [Test]
    public async Task given_two_plans_on_one_day_when_resolving_in_each_window_then_each_plan_supplies_its_block()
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
    public async Task given_two_plans_on_one_day_when_between_them_then_the_refresh_counts_down_to_the_second_plan()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 1, "Morning");
        var evening = PlanWithSlides(new TimeOnly(18, 0), new TimeOnly(22, 0), 3600, Rotation.Sequence, 1, "Evening");
        var (schedule, plans) = Week([(DayOfWeek.Monday, morning), (DayOfWeek.Monday, evening)]);

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 17, 30), Settings);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
        await Assert.That(resolution.RefreshRateSeconds).IsEqualTo(Settings.Clamp(1800));
    }

    [Test]
    public async Task given_a_skipped_slide_when_resolving_then_the_rotation_uses_the_remaining_slides()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 3);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var slides = plan.Blocks[0].Slides;
        var skipped = new HashSet<SlideId> { slides[1].Id };

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10, 30), Settings, skipped);

        await Assert.That(resolution.Slide!.Id).IsEqualTo(slides[2].Id);
    }

    [Test]
    public async Task given_every_slide_skipped_when_resolving_then_the_device_is_idle()
    {
        var plan = PlanWithSlides(new TimeOnly(9, 0), new TimeOnly(17, 0), 3600, Rotation.Sequence, 2);
        var (schedule, plans) = SingleDay(DayOfWeek.Monday, plan);
        var skipped = plan.Blocks[0].Slides.Select(slide => slide.Id).ToHashSet();

        var resolution = Scheduler.Resolve(schedule, plans, On(DayOfWeek.Monday, 10), Settings, skipped);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Idle);
    }
}
