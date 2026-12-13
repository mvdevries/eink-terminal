using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Devices;

public enum DisplaySelection
{
    Content,
    Error,
    Idle,
}

public static class DeviceDisplayFactory
{
    public static DeviceDisplay Pending(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Pending, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay Idle(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Idle, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay Error(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Error, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay Content(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Content, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DisplaySelection Select(ScheduleResolution resolution, Render? okRender, Render? failedRender)
    {
        if (resolution.Outcome == ScheduleOutcome.Slide && okRender is not null)
        {
            return DisplaySelection.Content;
        }

        if (resolution.Outcome == ScheduleOutcome.Slide && failedRender is not null)
        {
            return DisplaySelection.Error;
        }

        return DisplaySelection.Idle;
    }
}
