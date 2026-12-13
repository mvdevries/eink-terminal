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
    SystemViewRenderResolver systemViewResolver,
    SystemSettingsProvider settingsProvider,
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
            _ => await IdleDisplayAsync(resolution.RefreshRateSeconds, cancellationToken),
        };
    }

    private async Task<Result<DeviceDisplay>> PendingDisplayAsync(int refreshRateSeconds, CancellationToken cancellationToken)
    {
        var filename = await systemViewResolver.ResolveFilenameAsync(SystemView.Pending(), cancellationToken);
        return filename.IsSuccess
            ? DeviceDisplayFactory.Pending(ImageUrl(filename.Value), filename.Value, refreshRateSeconds)
            : filename.Error;
    }

    private async Task<Result<DeviceDisplay>> IdleDisplayAsync(int refreshRateSeconds, CancellationToken cancellationToken)
    {
        var message = await IdleMessageAsync(cancellationToken);
        var filename = await systemViewResolver.ResolveFilenameAsync(SystemView.Idle(message), cancellationToken);
        return filename.IsSuccess
            ? DeviceDisplayFactory.Idle(ImageUrl(filename.Value), filename.Value, refreshRateSeconds)
            : filename.Error;
    }

    private async Task<Result<DeviceDisplay>> ErrorDisplayAsync(Render failed, int refreshRateSeconds, CancellationToken cancellationToken)
    {
        var filename = await systemViewResolver.ResolveFilenameAsync(SystemView.Error(failed.Error ?? string.Empty), cancellationToken);
        return filename.IsSuccess
            ? DeviceDisplayFactory.Error(ImageUrl(filename.Value), filename.Value, refreshRateSeconds)
            : filename.Error;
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

    private async Task<string> IdleMessageAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetAsync(cancellationToken);
        return string.IsNullOrWhiteSpace(settings?.IdleMessage)
            ? SystemSettings.DefaultIdleMessage
            : settings!.IdleMessage;
    }

    private string ImageUrl(string filename) =>
        new Uri(new Uri(options.Value.EffectivePublicBaseUrl, UriKind.Absolute), $"/api/images/{Uri.EscapeDataString(filename)}").ToString();

    private sealed record PlacementRenders(Render? Ok, Render? Failed)
    {
        public static readonly PlacementRenders None = new(null, null);
    }
}
