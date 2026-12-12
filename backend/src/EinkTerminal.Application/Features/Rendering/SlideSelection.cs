using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public static class SlideSelection
{
    public static IReadOnlyList<Slide> CurrentAndNext(ScheduleResolution current, ScheduleResolution next)
    {
        var selected = new List<Slide>();

        if (current.Slide is { } currentSlide)
        {
            selected.Add(currentSlide);
        }

        if (next.Slide is { } nextSlide && selected.All(slide => slide.Id != nextSlide.Id))
        {
            selected.Add(nextSlide);
        }

        return selected;
    }
}
