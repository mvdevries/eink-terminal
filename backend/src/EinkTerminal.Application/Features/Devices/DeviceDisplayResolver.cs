using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Application.Options;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Application.Features.Devices;

public sealed class DeviceDisplayResolver(
    ScheduleResolver scheduleResolver,
    IRenderRepository renderRepository,
    IImageStore imageStore,
    SystemViewRenderResolver systemViewResolver,
    SystemSettingsProvider settingsProvider,
    StateScreenSettingsReader stateScreenSettings,
    StateScreenRenderRegistry stateScreenRenders,
    IOptions<EinkTerminalOptions> options,
    TimeProvider timeProvider) : IDeviceDisplayResolver
{
    public async Task<Result<DeviceDisplay>> ResolveAsync(Device device, CancellationToken cancellationToken)
    {
        if (device.Pairing.Status != PairingStatus.Claimed)
        {
            var pendingRefresh = await PendingRefreshAsync(cancellationToken);
            return await PendingDisplayAsync(pendingRefresh, cancellationToken);
        }

        var now = timeProvider.GetUtcNow();
        var resolution = await scheduleResolver.ResolveForDeviceAsync(device.Id, now, cancellationToken);
        var placement = await ResolvePlacementRendersAsync(resolution, cancellationToken);

        var selection = DeviceDisplayFactory.Select(resolution, placement.Ok, placement.Failed);
        return selection switch
        {
            DisplaySelection.Content => DeviceDisplayFactory.Content(placement.Ok!, ImageUrl(placement.Ok!.Filename), resolution.RefreshRateSeconds),
            DisplaySelection.Error => await ErrorDisplayAsync(placement.Failed!, resolution.RefreshRateSeconds, cancellationToken),
            _ => await StateDisplayAsync(device.Id, resolution, now, cancellationToken),
        };
    }

    private async Task<Result<DeviceDisplay>> PendingDisplayAsync(int refreshRateSeconds, CancellationToken cancellationToken)
    {
        var render = await systemViewResolver.ResolveAsync(SystemView.Pending(), cancellationToken);
        return render.IsSuccess
            ? DeviceDisplayFactory.Pending(render.Value, ImageUrl(render.Value.Filename), refreshRateSeconds)
            : render.Error;
    }

    private async Task<Result<DeviceDisplay>> StateDisplayAsync(
        DeviceId deviceId,
        ScheduleResolution resolution,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var settings = await stateScreenSettings.LoadAsync(cancellationToken);
        var chosen = await ChosenViewRenderAsync(deviceId, resolution, settings, cancellationToken);
        if (chosen is not null)
        {
            return DeviceDisplayFactory.ForState(resolution, chosen, ImageUrl(chosen.Filename));
        }

        var render = await systemViewResolver.ResolveAsync(settings.BuiltInViewFor(resolution, now), cancellationToken);
        return render.IsSuccess
            ? DeviceDisplayFactory.ForState(resolution, render.Value, ImageUrl(render.Value.Filename))
            : render.Error;
    }

    private async Task<Render?> ChosenViewRenderAsync(
        DeviceId deviceId,
        ScheduleResolution resolution,
        StateScreenSettings settings,
        CancellationToken cancellationToken)
    {
        if (settings.ChosenViewFor(resolution.Outcome) is not { } viewId
            || stateScreenRenders.Find(deviceId, resolution.Outcome, viewId) is not { } renderId)
        {
            return null;
        }

        var render = await renderRepository.GetAsync(renderId, cancellationToken);
        return render is { Status: RenderStatus.Ok, ImagePath: { } imagePath } && await ImageExistsAsync(imagePath, cancellationToken)
            ? render
            : null;
    }

    private async Task<bool> ImageExistsAsync(string imagePath, CancellationToken cancellationToken)
    {
        var stream = await imageStore.OpenReadAsync(imagePath, cancellationToken);
        if (stream is null)
        {
            return false;
        }

        await stream.DisposeAsync();
        return true;
    }

    private async Task<Result<DeviceDisplay>> ErrorDisplayAsync(Render failed, int refreshRateSeconds, CancellationToken cancellationToken)
    {
        var render = await systemViewResolver.ResolveAsync(SystemView.Error(failed.Error ?? string.Empty), cancellationToken);
        return render.IsSuccess
            ? DeviceDisplayFactory.Error(render.Value, ImageUrl(render.Value.Filename), refreshRateSeconds)
            : render.Error;
    }

    private async Task<PlacementRenders> ResolvePlacementRendersAsync(ScheduleResolution resolution, CancellationToken cancellationToken)
    {
        if (resolution.Slide is null)
        {
            return PlacementRenders.None;
        }

        Render? failed = null;
        foreach (var view in resolution.Slide.Views)
        {
            var latest = await renderRepository.FindLatestForPlacementAsync(view.Id, cancellationToken);
            if (latest is { Status: RenderStatus.Ok })
            {
                return new PlacementRenders(latest, null);
            }

            failed ??= latest is { Status: RenderStatus.Failed } ? latest : null;
        }

        return new PlacementRenders(null, failed);
    }

    private async Task<int> PendingRefreshAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetAsync(cancellationToken);
        return settings is { RefreshMinSeconds: > 0 }
            ? settings.RefreshMinSeconds
            : SystemSettings.DefaultRefreshMinSeconds;
    }

    private string ImageUrl(string filename) => DeviceImageUrl.For(options.Value, filename);

    private sealed record PlacementRenders(Render? Ok, Render? Failed)
    {
        public static readonly PlacementRenders None = new(null, null);
    }
}
