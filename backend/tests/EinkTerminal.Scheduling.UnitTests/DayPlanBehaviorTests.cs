using EinkTerminal.Domain.Scheduling;
using static EinkTerminal.Scheduling.UnitTests.SchedulingTestData;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class DayPlanBehaviorTests
{
    [Test]
    [DisplayName("given a blank name when creating a day plan then it fails")]
    public async Task GivenABlankNameWhenCreatingADayPlanThenItFails()
    {
        var result = DayPlan.Create(SampleScheduleId, "   ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("day_plan.empty_name");
    }

    [Test]
    [DisplayName("given a name when creating a day plan then it is trimmed")]
    public async Task GivenANameWhenCreatingADayPlanThenItIsTrimmed()
    {
        var result = DayPlan.Create(SampleScheduleId, "  Workday  ");

        await Assert.That(result.Value.Name).IsEqualTo("Workday");
    }

    [Test]
    [DisplayName("given an end before the start when adding a block then it fails")]
    public async Task GivenAnEndBeforeTheStartWhenAddingABlockThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(new TimeOnly(10, 0), new TimeOnly(9, 0), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.invalid_time_range");
    }

    [Test]
    [DisplayName("given an end at midnight when adding a block then it runs until the end of the day")]
    public async Task GivenAnEndAtMidnightWhenAddingABlockThenItRunsUntilTheEndOfTheDay()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(new TimeOnly(18, 0), TimeOnly.MinValue, 300, Rotation.Sequence);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a start and end at midnight when adding a block then it covers the whole day")]
    public async Task GivenAStartAndEndAtMidnightWhenAddingABlockThenItCoversTheWholeDay()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(TimeOnly.MinValue, TimeOnly.MinValue, 300, Rotation.Sequence);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a block until midnight when adding a later overlapping block then it fails")]
    public async Task GivenABlockUntilMidnightWhenAddingALaterOverlappingBlockThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        plan.AddBlock(new TimeOnly(18, 0), TimeOnly.MinValue, 300, Rotation.Sequence);

        var result = plan.AddBlock(new TimeOnly(23, 0), new TimeOnly(23, 30), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.overlaps");
    }

    [Test]
    [DisplayName("given a non positive interval when adding a block then it fails")]
    public async Task GivenANonPositiveIntervalWhenAddingABlockThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 0, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.invalid_interval");
    }

    [Test]
    [DisplayName("given an overlapping window when adding a block then it fails")]
    public async Task GivenAnOverlappingWindowWhenAddingABlockThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence);

        var result = plan.AddBlock(new TimeOnly(9, 30), new TimeOnly(10, 30), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.overlaps");
    }

    [Test]
    [DisplayName("given adjacent windows when adding a block then it succeeds")]
    public async Task GivenAdjacentWindowsWhenAddingABlockThenItSucceeds()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence);

        var result = plan.AddBlock(new TimeOnly(10, 0), new TimeOnly(11, 0), 300, Rotation.Sequence);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a block resized within its own window when updating then overlap ignores itself")]
    public async Task GivenABlockResizedWithinItsOwnWindowWhenUpdatingThenOverlapIgnoresItself()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.UpdateBlock(block.Id, new TimeOnly(9, 30), new TimeOnly(10, 0), 300, Rotation.Shuffle);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(plan.Blocks[0].Rotation).IsEqualTo(Rotation.Shuffle);
    }

    [Test]
    [DisplayName("given another block when updating into its window then it fails")]
    public async Task GivenAnotherBlockWhenUpdatingIntoItsWindowThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var first = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        plan.AddBlock(new TimeOnly(11, 0), new TimeOnly(12, 0), 300, Rotation.Sequence);

        var result = plan.UpdateBlock(first.Id, new TimeOnly(9, 0), new TimeOnly(11, 30), 300, Rotation.Sequence);

        await Assert.That(result.Error.Code).IsEqualTo("block.overlaps");
    }

    [Test]
    [DisplayName("given a full layout with a half view when adding a slide then it fails")]
    public async Task GivenAFullLayoutWithAHalfViewWhenAddingASlideThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.AddSlide(block.Id, Layout.Full, [LeftView()]);

        await Assert.That(result.Error.Code).IsEqualTo("slide.invalid_full_layout");
    }

    [Test]
    [DisplayName("given a split layout with left and right when adding a slide then it succeeds")]
    public async Task GivenASplitLayoutWithLeftAndRightWhenAddingASlideThenItSucceeds()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.AddSlide(block.Id, Layout.Split, [LeftView(), RightView()]);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Views.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given a split layout without a right view when adding a slide then it fails")]
    public async Task GivenASplitLayoutWithoutARightViewWhenAddingASlideThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;

        var result = plan.AddSlide(block.Id, Layout.Split, [LeftView(), LeftView()]);

        await Assert.That(result.Error.Code).IsEqualTo("slide.invalid_split_layout");
    }

    [Test]
    [DisplayName("given slides in order when reordering then the order is applied")]
    public async Task GivenSlidesInOrderWhenReorderingThenTheOrderIsApplied()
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
    [DisplayName("given an incomplete order when reordering then it fails")]
    public async Task GivenAnIncompleteOrderWhenReorderingThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;
        var block = plan.AddBlock(new TimeOnly(9, 0), new TimeOnly(10, 0), 300, Rotation.Sequence).Value;
        var first = plan.AddSlide(block.Id, Layout.Full, [FullView()]).Value;
        plan.AddSlide(block.Id, Layout.Full, [FullView()]);

        var result = plan.ReorderSlides(block.Id, [first.Id]);

        await Assert.That(result.Error.Code).IsEqualTo("slide.incomplete_order");
    }

    [Test]
    [DisplayName("given a removed slide when removing then remaining slides are renumbered")]
    public async Task GivenARemovedSlideWhenRemovingThenRemainingSlidesAreRenumbered()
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
    [DisplayName("given an unknown block when adding a slide then it fails")]
    public async Task GivenAnUnknownBlockWhenAddingASlideThenItFails()
    {
        var plan = DayPlan.Create(SampleScheduleId, "Plan").Value;

        var result = plan.AddSlide(BlockId.New(), Layout.Full, [FullView()]);

        await Assert.That(result.Error.Code).IsEqualTo("block.not_found");
    }
}
