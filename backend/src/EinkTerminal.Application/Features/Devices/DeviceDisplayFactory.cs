using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Devices;

public static class DeviceDisplayFactory
{
    public static DeviceDisplay Pending(string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Pending, imageUrl, string.Empty, refreshRateSeconds, null, null);

    public static DeviceDisplay Idle(string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Idle, imageUrl, string.Empty, refreshRateSeconds, null, null);

    public static DeviceDisplay Content(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Content, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay ForSchedule(ScheduleResolution resolution, Render? render, string idleImageUrl, string contentImageUrl)
    {
        if (resolution.Outcome == ScheduleOutcome.Slide && render is not null)
        {
            return Content(render, contentImageUrl, resolution.RefreshRateSeconds);
        }

        return Idle(idleImageUrl, resolution.RefreshRateSeconds);
    }
}
