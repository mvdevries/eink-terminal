using EinkTerminal.Domain.Scheduling;
using static EinkTerminal.Scheduling.UnitTests.SchedulingTestData;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class DayPlanBehaviorTests
{
    [Test]
    public async Task given_a_blank_name_when_creating_a_day_plan_then_it_fails()
    {
        var result = DayPlan.Create(SampleScheduleId, "   ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("day_plan.empty_name");
    }

    [Test]
    public async Task given_a_name_when_creating_a_day_plan_then_it_is_trimmed()
    {
        var result = DayPlan.Create(SampleScheduleId, "  Workday  ");

        await Assert.That(result.Value.Name).IsEqualTo("Workday");
    }

    [Test]
    public async Task given_an_end_before_the_start_when_adding_a_block_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(new TimeOnly(10, 0), new TimeOnly(9, 0), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.invalid_time_range");
    }

    [Test]
    public async Task given_an_end_at_midnight_when_adding_a_block_then_it_runs_until_the_end_of_the_day()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(new TimeOnly(18, 0), TimeOnly.MinValue, 300, Rotation.Sequence);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task given_a_start_and_end_at_midnight_when_adding_a_block_then_it_covers_the_whole_day()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(TimeOnly.MinValue, TimeOnly.MinValue, 300, Rotation.Sequence);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task given_a_block_until_midnight_when_adding_a_later_overlapping_block_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        plan.AddBlock(new TimeOnly(18, 0), TimeOnly.MinValue, 300, Rotation.Sequence);

        var result = plan.AddBlock(new TimeOnly(23, 0), new TimeOnly(23, 30), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.overlaps");
    }

    [Test]
    public async Task given_a_non_positive_interval_when_adding_a_block_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 0, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.invalid_interval");
    }

    [Test]
    public async Task given_an_overlapping_window_when_adding_a_block_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence);

        var result = plan.AddBlock(new TimeOnly(9, 30), new TimeOnly(10, 30), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.overlaps");
    }

    [Test]
    public async Task given_adjacent_windows_when_adding_a_block_then_it_succeeds()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence);

        var result = plan.AddBlock(new TimeOnly(10, 0), new TimeOnly(11, 0), 300, Rotation.Sequence);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task given_a_block_resized_within_its_own_window_when_updating_then_overlap_ignores_itself()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.UpdateBlock(block.Id, new TimeOnly(9, 30), new TimeOnly(10, 0), 300, Rotation.Shuffle);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(plan.Blocks[0].Rotation).IsEqualTo(Rotation.Shuffle);
    }

    [Test]
    public async Task given_another_block_when_updating_into_its_window_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var first = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        plan.AddBlock(new TimeOnly(11, 0), new TimeOnly(12, 0), 300, Rotation.Sequence);

        var result = plan.UpdateBlock(first.Id, new TimeOnly(9, 0), new TimeOnly(11, 30), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.overlaps");
    }

    [Test]
    public async Task given_a_full_layout_with_a_half_view_when_adding_a_slide_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.AddSlide(block.Id, Layout.Full, [LeftView()]);

        await Assert.That(result.Error.Code).IsEqualTo("slide.invalid_full_layout");
    }

    [Test]
    public async Task given_a_split_layout_with_left_and_right_when_adding_a_slide_then_it_succeeds()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.AddSlide(block.Id, Layout.Split, [LeftView(), RightView()]);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Views.Count).IsEqualTo(2);
    }

    [Test]
    public async Task given_a_split_layout_without_a_right_view_when_adding_a_slide_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.AddSlide(block.Id, Layout.Split, [LeftView(), LeftView()]);

        await Assert.That(result.Error.Code).IsEqualTo("slide.invalid_split_layout");
    }

    [Test]
    public async Task given_slides_in_order_when_reordering_then_the_order_is_applied()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        var first = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;
        var second = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;
        var third = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;

        var result = plan.ReorderSlides(block.Id, [third.Id, first.Id, second.Id]);

        await Assert.That(result.IsSuccess).IsTrue();
        var ordered = plan.Blocks[0].Slides;
        await Assert.That(ordered[0].Id).IsEqualTo(third.Id);
        await Assert.That(ordered[1].Id).IsEqualTo(first.Id);
        await Assert.That(ordered[2].Id).IsEqualTo(second.Id);
    }

    [Test]
    public async Task given_an_incomplete_order_when_reordering_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        var first = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;
        plan.AddSlide(block.Id, Layout.Full, [FullView()]);

        var result = plan.ReorderSlides(block.Id, [first.Id]);

        await Assert.That(result.Error.Code).IsEqualTo("slide.incomplete_order");
    }

    [Test]
    public async Task given_a_removed_slide_when_removing_then_remaining_slides_are_renumbered()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        var first = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;
        var second = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;

        plan.RemoveSlide(block.Id, first.Id);

        await Assert.That(plan.Blocks[0].Slides.Count).IsEqualTo(1);
        await Assert.That(plan.Blocks[0].Slides[0].Id).IsEqualTo(second.Id);
        await Assert.That(plan.Blocks[0].Slides[0].Order).IsEqualTo(0);
    }

    [Test]
    public async Task given_an_unknown_block_when_adding_a_slide_then_it_fails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddSlide(BlockId.New(), Layout.Full, [FullView()]);

        await Assert.That(result.Error.Code).IsEqualTo("block.not_found");
    }
}
