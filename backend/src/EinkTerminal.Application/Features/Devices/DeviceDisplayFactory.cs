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
    public static DeviceDisplay Pending(string imageUrl, string filename, int refreshRateSeconds) =>
        new(DisplayKind.Pending, imageUrl, filename, refreshRateSeconds, null, null);

    public static DeviceDisplay Idle(string imageUrl, string filename, int refreshRateSeconds) =>
        new(DisplayKind.Idle, imageUrl, filename, refreshRateSeconds, null, null);

    public static DeviceDisplay Error(string imageUrl, string filename, int refreshRateSeconds) =>
        new(DisplayKind.Error, imageUrl, filename, refreshRateSeconds, null, null);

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
