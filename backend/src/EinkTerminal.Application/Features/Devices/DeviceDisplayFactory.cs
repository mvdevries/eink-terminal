using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Devices;

public enum DisplaySelection
{
    Content,
    Error,
    Sleeping,
    NothingScheduled,
}

public static class DeviceDisplayFactory
{
    public static DeviceDisplay Pending(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Pending, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay Sleeping(Render render, string imageUrl, int refreshRateSeconds, DateTimeOffset? sleepUntil) =>
        new(DisplayKind.Sleeping, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt, sleepUntil);

    public static DeviceDisplay NothingScheduled(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.NothingScheduled, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay Error(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Error, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay Content(Render render, string imageUrl, int refreshRateSeconds) =>
        new(DisplayKind.Content, imageUrl, render.Filename, refreshRateSeconds, render.Id.Value, render.CreatedAt);

    public static DeviceDisplay ForState(ScheduleResolution resolution, Render render, string imageUrl) =>
        resolution.Outcome == ScheduleOutcome.Sleeping
            ? Sleeping(render, imageUrl, resolution.RefreshRateSeconds, resolution.SleepUntil)
            : NothingScheduled(render, imageUrl, resolution.RefreshRateSeconds);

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

        return resolution.Outcome == ScheduleOutcome.Sleeping
            ? DisplaySelection.Sleeping
            : DisplaySelection.NothingScheduled;
    }

    public static string KindName(DisplayKind kind) => kind switch
    {
        DisplayKind.Content => "content",
        DisplayKind.Pending => "pending",
        DisplayKind.Sleeping => "sleeping",
        DisplayKind.NothingScheduled => "nothingScheduled",
        DisplayKind.Error => "error",
        _ => "error",
    };
}
