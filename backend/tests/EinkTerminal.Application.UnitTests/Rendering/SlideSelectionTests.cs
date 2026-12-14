using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideSelectionTests
{
    [Test]
    [DisplayName("given a current and a different next slide when selecting then both are returned")]
    public async Task GivenACurrentAndADifferentNextSlideWhenSelectingThenBothAreReturned()
    {
        var plan = SlidePlan.WithSlides(2);
        var current = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 0), 60);
        var next = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 1), 60);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(2);
        await Assert.That(selected[0].Id).IsEqualTo(SlidePlan.Slide(plan, 0).Id);
        await Assert.That(selected[1].Id).IsEqualTo(SlidePlan.Slide(plan, 1).Id);
    }

    [Test]
    [DisplayName("given the same slide for current and next when selecting then it is returned once")]
    public async Task GivenTheSameSlideForCurrentAndNextWhenSelectingThenItIsReturnedOnce()
    {
        var plan = SlidePlan.WithSlides(1);
        var slide = SlidePlan.Slide(plan, 0);
        var current = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), slide, 60);
        var next = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), slide, 60);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(1);
        await Assert.That(selected[0].Id).IsEqualTo(slide.Id);
    }

    [Test]
    [DisplayName("given a current slide and an idle next when selecting then only the current slide is returned")]
    public async Task GivenACurrentSlideAndAnIdleNextWhenSelectingThenOnlyTheCurrentSlideIsReturned()
    {
        var plan = SlidePlan.WithSlides(1);
        var current = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 0), 60);
        var next = ScheduleResolution.NothingScheduled(300);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(1);
        await Assert.That(selected[0].Id).IsEqualTo(SlidePlan.Slide(plan, 0).Id);
    }

    [Test]
    [DisplayName("given an idle current and a next slide when selecting then the next slide is returned")]
    public async Task GivenAnIdleCurrentAndANextSlideWhenSelectingThenTheNextSlideIsReturned()
    {
        var plan = SlidePlan.WithSlides(1);
        var current = ScheduleResolution.NothingScheduled(300);
        var next = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 0), 60);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(1);
        await Assert.That(selected[0].Id).IsEqualTo(SlidePlan.Slide(plan, 0).Id);
    }

    [Test]
    [DisplayName("given an idle current and next when selecting then nothing is returned")]
    public async Task GivenAnIdleCurrentAndNextWhenSelectingThenNothingIsReturned()
    {
        var current = ScheduleResolution.NothingScheduled(300);
        var next = ScheduleResolution.NothingScheduled(300);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(0);
    }
}
