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
    SystemSettingsProvider settingsProvider,
    IInternalViewUrlBuilder viewUrlBuilder,
    IOptions<EinkTerminalOptions> options,
    TimeProvider timeProvider) : IDeviceDisplayResolver
{
    private const string PendingViewName = "pending";
    private const string IdleViewName = "idle";

    public async Task<Result<DeviceDisplay>> ResolveAsync(Device device, CancellationToken cancellationToken)
    {
        if (device.Pairing.Status != PairingStatus.Claimed)
        {
            var pendingRefresh = await PendingRefreshAsync(cancellationToken);
            var pendingView = viewUrlBuilder.ForSystemView(PendingViewName).ToString();
            return DeviceDisplayFactory.Pending(pendingView, pendingRefresh);
        }

        var now = timeProvider.GetUtcNow();
        var resolution = await scheduleResolver.ResolveForDeviceAsync(device.Id, now, cancellationToken);

        var render = await FindActiveRenderAsync(resolution, cancellationToken);
        var idleView = viewUrlBuilder.ForSystemView(IdleViewName).ToString();
        var contentUrl = render is null ? string.Empty : ImageUrl(render.Filename);
        return DeviceDisplayFactory.ForSchedule(resolution, render, idleView, contentUrl);
    }

    private async Task<Render?> FindActiveRenderAsync(ScheduleResolution resolution, CancellationToken cancellationToken)
    {
        if (resolution.Slide is null)
        {
            return null;
        }

        foreach (var view in resolution.Slide.Views)
        {
            var render = await renderRepository.FindLatestOkForPlacementAsync(view.Id, cancellationToken);
            if (render is not null)
            {
                return render;
            }
        }

        return null;
    }

    private async Task<int> PendingRefreshAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetAsync(cancellationToken);
        return settings is { RefreshMinSeconds: > 0 }
            ? settings.RefreshMinSeconds
            : SystemSettings.DefaultRefreshMinSeconds;
    }

    private string ImageUrl(string filename) =>
        new Uri(new Uri(options.Value.BaseUrl, UriKind.Absolute), $"/api/images/{Uri.EscapeDataString(filename)}").ToString();
}
