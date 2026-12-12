using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideSelectionTests
{
    [Test]
    public async Task Given_a_current_and_a_different_next_slide_when_selecting_then_both_are_returned()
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
    public async Task Given_the_same_slide_for_current_and_next_when_selecting_then_it_is_returned_once()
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
    public async Task Given_a_current_slide_and_an_idle_next_when_selecting_then_only_the_current_slide_is_returned()
    {
        var plan = SlidePlan.WithSlides(1);
        var current = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 0), 60);
        var next = ScheduleResolution.Idle(300);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(1);
        await Assert.That(selected[0].Id).IsEqualTo(SlidePlan.Slide(plan, 0).Id);
    }

    [Test]
    public async Task Given_an_idle_current_and_a_next_slide_when_selecting_then_the_next_slide_is_returned()
    {
        var plan = SlidePlan.WithSlides(1);
        var current = ScheduleResolution.Idle(300);
        var next = ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 0), 60);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(1);
        await Assert.That(selected[0].Id).IsEqualTo(SlidePlan.Slide(plan, 0).Id);
    }

    [Test]
    public async Task Given_an_idle_current_and_next_when_selecting_then_nothing_is_returned()
    {
        var current = ScheduleResolution.Idle(300);
        var next = ScheduleResolution.Idle(300);

        var selected = SlideSelection.CurrentAndNext(current, next);

        await Assert.That(selected.Count).IsEqualTo(0);
    }
}
