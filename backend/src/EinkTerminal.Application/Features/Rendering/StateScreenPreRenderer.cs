using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Rendering;

public interface IStateScreenPreRenderer
{
    Task RenderForClaimedDevicesAsync(CancellationToken cancellationToken);
}

public sealed class StateScreenPreRenderer(
    DatabaseContext database,
    ScheduleResolver scheduleResolver,
    StateScreenSettingsReader settingsReader,
    StateScreenRenderer renderer,
    StateScreenRenderRegistry registry,
    TimeProvider timeProvider) : IStateScreenPreRenderer
{
    public async Task RenderForClaimedDevicesAsync(CancellationToken cancellationToken)
    {
        var deviceIds = await ClaimedDeviceIdsAsync(cancellationToken);
        var settings = await settingsReader.LoadAsync(cancellationToken);
        if (!settings.HasChosenViews)
        {
            ForgetAll(deviceIds);
            return;
        }

        var now = timeProvider.GetUtcNow();
        foreach (var deviceId in deviceIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var resolution = await scheduleResolver.ResolveForDeviceAsync(deviceId, now, cancellationToken);
            await renderer.RenderAsync(deviceId, resolution, settings, now, cancellationToken);
        }
    }

    private void ForgetAll(IEnumerable<DeviceId> deviceIds)
    {
        foreach (var deviceId in deviceIds)
        {
            registry.Forget(deviceId);
        }
    }

    private async Task<IReadOnlyList<DeviceId>> ClaimedDeviceIdsAsync(CancellationToken cancellationToken) =>
        await database.Devices
            .AsNoTracking()
            .Where(device => device.Pairing.Status == PairingStatus.Claimed)
            .Select(device => device.Id)
            .ToListAsync(cancellationToken);
}
