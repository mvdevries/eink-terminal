using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Options;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Application.Features.QuickCycles;

public sealed partial class QuickCycleDisplay(
    DatabaseContext database,
    ViewRenderResolver viewRenderResolver,
    IOptions<EinkTerminalOptions> options,
    ILogger<QuickCycleDisplay> logger)
{
    public async Task<DeviceDisplay?> PressAsync(Device device, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (device.Pairing.Status != PairingStatus.Claimed)
        {
            return null;
        }

        var cycle = await database.QuickCycles.FirstOrDefaultAsync(value => value.DeviceId == device.Id, cancellationToken);
        if (cycle is not { Enabled: true })
        {
            return null;
        }

        var available = await ExistingViewIdsAsync(cycle.OrderedViewIds(), cancellationToken);
        if (available.Count == 0)
        {
            return null;
        }

        var index = cycle.IndexForPressAt(now, available.Count);
        var display = await DisplayViewAsync(device, available[index], cycle.TimeoutSeconds, cancellationToken);
        if (display is null)
        {
            return null;
        }

        cycle.RecordPress(index, now);
        await database.SaveChangesAsync(cancellationToken);
        return display;
    }

    private async Task<DeviceDisplay?> DisplayViewAsync(
        Device device,
        ViewId viewId,
        int refreshRateSeconds,
        CancellationToken cancellationToken)
    {
        var render = await viewRenderResolver.ResolveAsync(viewId, cancellationToken);
        if (render.IsFailure)
        {
            LogCycleViewUnavailable(logger, device.Id.Value, viewId.Value, render.Error.Code);
            return null;
        }

        var imageUrl = DeviceImageUrl.For(options.Value, render.Value.Filename);
        return DeviceDisplayFactory.Content(render.Value, imageUrl, refreshRateSeconds);
    }

    private async Task<IReadOnlyList<ViewId>> ExistingViewIdsAsync(IReadOnlyList<ViewId> ordered, CancellationToken cancellationToken)
    {
        if (ordered.Count == 0)
        {
            return [];
        }

        var existing = await database.Set<View>()
            .AsNoTracking()
            .Where(view => ordered.Contains(view.Id))
            .Select(view => view.Id)
            .ToListAsync(cancellationToken);
        return ordered.Where(existing.Contains).ToList();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Quick cycle view {ViewId} for device {DeviceId} could not be shown ({Code}); falling back to the schedule.")]
    private static partial void LogCycleViewUnavailable(ILogger logger, Guid deviceId, Guid viewId, string code);
}
